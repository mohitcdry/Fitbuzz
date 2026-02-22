using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;

namespace FitnessHub.Services;

/// <summary>
/// Sends prompts to OpenRouter API (model: openai/gpt-4o-mini) with streaming SSE.
/// Falls back to a rich demo plan if the API key is absent or the call fails.
/// </summary>
public class AIService
{
    private readonly IConfiguration     _config;
    private readonly IHttpClientFactory _factory;
    private readonly ILogger<AIService> _logger;

    private const string SystemPrompt =
        "You are a certified fitness coach and dietitian for a digital platform. " +
        "Give concise, practical, evidence-based workout and nutrition advice. " +
        "Use Markdown: ## for sections, **bold** for key terms, bullet points for lists. " +
        "All advice is for home/park training with minimal equipment. Be direct and brief.";

    public AIService(IConfiguration config, IHttpClientFactory factory, ILogger<AIService> logger)
    {
        _config  = config;
        _factory = factory;
        _logger  = logger;
    }

    /// <summary>
    /// Builds the initial user prompt from the profile form inputs.
    /// </summary>
    public static string BuildProfilePrompt(
        string planType, int age, double weightKg, double heightCm,
        string goal, string experienceLevel, string dietaryPreference, string? conditions)
    {
        var condText = string.IsNullOrWhiteSpace(conditions) ? "no known health conditions" : conditions;
        var dietNote = dietaryPreference == "No restriction" ? "" : $" They follow a {dietaryPreference} diet.";

        return planType switch
        {
            "Diet" =>
                $"Create a detailed 7-day diet plan for a {experienceLevel.ToLower()} {age}-year-old, " +
                $"{weightKg} kg, {heightCm} cm person whose goal is '{goal}'.{dietNote} " +
                $"They have {condText}. Include meals with approximate calories and macros per day.",

            "Workout" =>
                $"Create a detailed 7-day digital/home workout plan for a {experienceLevel.ToLower()} {age}-year-old, " +
                $"{weightKg} kg, {heightCm} cm person whose goal is '{goal}'. " +
                $"They have {condText}. Include exercises, sets, reps, rest periods and video cue tips.",

            _ =>
                $"Create a comprehensive 7-day digital fitness programme (workout + diet) for a " +
                $"{experienceLevel.ToLower()} {age}-year-old, {weightKg} kg, {heightCm} cm person " +
                $"whose goal is '{goal}'.{dietNote} They have {condText}. " +
                $"Cover daily training schedule and full nutrition plan."
        };
    }

    /// <summary>
    /// Streams AI response tokens as an async sequence via Server-Sent Events.
    /// Yields individual text chunks as they arrive from OpenRouter.
    /// </summary>
    public async IAsyncEnumerable<string> StreamAsync(
        string userMessage,
        string? historyJson = null,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var apiKey  = _config["OpenRouter:ApiKey"];
        var model   = _config["OpenRouter:Model"] ?? "openai/gpt-4o-mini";
        var baseUrl = _config["OpenRouter:BaseUrl"] ?? "https://openrouter.ai/api/v1/chat/completions";

        // Demo mode — simulate streaming character by character
        if (string.IsNullOrWhiteSpace(apiKey) || apiKey.StartsWith("YOUR_"))
        {
            var demo = GetDemoResponse(userMessage);
            foreach (var ch in demo)
            {
                if (ct.IsCancellationRequested) yield break;
                yield return ch.ToString();
                await Task.Delay(8, ct).ConfigureAwait(false);
            }
            yield break;
        }

        // Build messages array with optional conversation history
        var messages = new List<object>
        {
            new { role = "system", content = SystemPrompt }
        };

        if (!string.IsNullOrWhiteSpace(historyJson))
        {
            try
            {
                var history = JsonSerializer.Deserialize<List<HistoryEntry>>(historyJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (history != null)
                    messages.AddRange(history.Select(h => (object)new { role = h.Role, content = h.Content }));
            }
            catch { /* ignore malformed history */ }
        }

        messages.Add(new { role = "user", content = userMessage });

        var requestBody = new
        {
            model,
            messages,
            stream      = true,
            max_tokens  = 900,
            temperature = 0.5
        };

        HttpResponseMessage? response = null;
        string? demoFallback = null;

        // ── Phase 1: establish HTTP connection (no yields allowed in try/catch) ──
        try
        {
            var client = _factory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(90);
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);
            client.DefaultRequestHeaders.TryAddWithoutValidation("HTTP-Referer", "http://localhost");
            client.DefaultRequestHeaders.TryAddWithoutValidation("X-Title", "FitnessHub");

            var req = new HttpRequestMessage(HttpMethod.Post, baseUrl)
            {
                Content = new StringContent(
                    JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json")
            };

            response = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct)
                                   .ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                var err = await response.Content.ReadAsStringAsync(ct);
                _logger.LogWarning("OpenRouter API error {Status}: {Body}", response.StatusCode, err);
                demoFallback = GetDemoResponse(userMessage);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error initiating OpenRouter stream");
            demoFallback = GetDemoResponse(userMessage);
        }

        // ── Phase 2: yield (must be outside try/catch with a catch clause) ────
        if (demoFallback != null)
        {
            foreach (var ch in demoFallback)
            {
                if (ct.IsCancellationRequested) yield break;
                yield return ch.ToString();
                await Task.Delay(4, ct).ConfigureAwait(false);
            }
            yield break;
        }

        // Stream SSE lines from OpenRouter
        await using var stream = await response.Content.ReadAsStreamAsync(ct).ConfigureAwait(false);
        using var reader = new System.IO.StreamReader(stream);

        while (!reader.EndOfStream && !ct.IsCancellationRequested)
        {
            var line = await reader.ReadLineAsync().ConfigureAwait(false);
            if (string.IsNullOrWhiteSpace(line) || !line.StartsWith("data: ")) continue;

            var data = line[6..];
            if (data == "[DONE]") yield break;

            string? token = null;
            try
            {
                using var doc   = JsonDocument.Parse(data);
                var delta       = doc.RootElement.GetProperty("choices")[0].GetProperty("delta");
                if (delta.TryGetProperty("content", out var el))
                    token = el.GetString();
            }
            catch { continue; }

            if (!string.IsNullOrEmpty(token))
                yield return token;
        }
    }

    // ── Demo fallback (rich, well-formatted) ─────────────────────────────
    private static string GetDemoResponse(string message)
    {
        var lower = message.ToLowerInvariant();
        if (lower.Contains("substitute") || lower.Contains("replace") || lower.Contains("instead"))
            return "Great question! Here are some solid substitutes:\n\n" +
                   "- **Squats → Goblet Squats** using a water bottle or dumbbell\n" +
                   "- **Bench Press → Push-Up Progressions** (incline → flat → decline)\n" +
                   "- **Deadlifts → Romanian Deadlifts** with resistance bands\n" +
                   "- **Pull-Ups → Resistance Band Rows** anchored to a door\n\n" +
                   "> 💡 *This is a demo response. Add your OpenRouter key to get live AI answers.*";

        if (lower.Contains("diet") || lower.Contains("meal") || lower.Contains("eat") || lower.Contains("nutrition"))
            return "## 7-Day Digital Nutrition Plan\n\n" +
                   "**Daily Targets:** ~1,950 kcal | Protein 40% | Carbs 35% | Fat 25%\n\n" +
                   "| Day | Breakfast | Lunch | Dinner |\n|---|---|---|---|\n" +
                   "| Mon | Oats + banana + PB | Grilled chicken + rice | Salmon + broccoli |\n" +
                   "| Tue | Eggs + toast | Tuna wrap | Lentil soup |\n" +
                   "| Wed | Greek yogurt + granola | Chicken salad | Stir-fry tofu + noodles |\n" +
                   "| Thu | Smoothie bowl | Brown rice + beef | Veg omelette |\n" +
                   "| Fri | Avocado toast | Turkey sandwich | Baked cod + sweet potato |\n" +
                   "| Sat | Pancakes + berries | Quinoa salad | Chicken curry + rice |\n" +
                   "| Sun | Full breakfast | Meal prep leftovers | Rest & light snacking |\n\n" +
                   "> ⚠️ *Demo plan — add your OpenRouter API key for a personalised AI-generated plan.*";

        return "## Your 7-Day Digital Fitness Programme\n\n" +
               "**Monday – Upper Body**\n- Push-Ups 4×12 | Pike Press 3×10 | Tricep Dips 3×15\n\n" +
               "**Tuesday – Lower Body**\n- Bodyweight Squats 4×15 | Lunges 3×12 each | Glute Bridges 3×20\n\n" +
               "**Wednesday – Active Recovery**\n- 30-min walk or yoga flow\n\n" +
               "**Thursday – Core & Cardio**\n- Plank 3×60s | Mountain Climbers 3×30 | Burpees 4×10\n\n" +
               "**Friday – Full Body**\n- Squat to Press 3×12 | Renegade Row 3×10 | Jump Squats 3×15\n\n" +
               "**Saturday – Endurance**\n- 20-min HIIT circuit (40/20 intervals)\n\n" +
               "**Sunday – Rest & Reflect**\n\n" +
               "> ⚠️ *Demo plan — add your OpenRouter API key for a personalised AI-generated plan.*";
    }

    // ── Helper record for deserialising conversation history ─────────────
    private sealed record HistoryEntry(string Role, string Content);
}
