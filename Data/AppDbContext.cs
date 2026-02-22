using Microsoft.EntityFrameworkCore;
using FitnessHub.Models;

namespace FitnessHub.Data;

/// <summary>
/// Entity Framework Core DbContext for FitnessHub.
/// Registers all entity sets and seeds default data so the app works
/// immediately after running migrations.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // ── Entity Sets ──────────────────────────────────────────────────────────
    public DbSet<User> Users { get; set; }
    public DbSet<MembershipPlan> MembershipPlans { get; set; }
    public DbSet<Registration> Registrations { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<FitnessProgram> FitnessPrograms { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<GalleryItem> GalleryItems { get; set; }
    public DbSet<ContactMessage> ContactMessages { get; set; }
    public DbSet<BlogPost> BlogPosts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ── Decimal precision ─────────────────────────────────────────────
        modelBuilder.Entity<MembershipPlan>()
            .Property(m => m.Price).HasPrecision(10, 2);
        modelBuilder.Entity<Payment>()
            .Property(p => p.Amount).HasPrecision(10, 2);

        // ── Relationships ─────────────────────────────────────────────────
        modelBuilder.Entity<Registration>()
            .HasOne(r => r.User).WithMany(u => u.Registrations)
            .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Registration>()
            .HasOne(r => r.MembershipPlan).WithMany(m => m.Registrations)
            .HasForeignKey(r => r.MembershipPlanId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.User).WithMany(u => u.Payments)
            .HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.Registration).WithOne(r => r.Payment)
            .HasForeignKey<Payment>(p => p.RegistrationId).OnDelete(DeleteBehavior.Restrict);

        // ── Seed: Admin user ──────────────────────────────────────────────
        // Password: Admin@123  (static BCrypt hash — do NOT regenerate to keep migrations stable)
        const string adminHash = "$2a$11$2ITcM/EILM6FqICp1sM/xecSEQl837DHjDRsNBl3bzXVTAh6MM0H2";
        modelBuilder.Entity<User>().HasData(new User
        {
            Id = 1,
            Name = "Admin",
            Email = "admin@fitnesshub.com",
            PasswordHash = adminHash,
            Role = "Admin",
            CreatedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        // ── Seed: Membership plans (digital-only SaaS tiers) ─────────────
        modelBuilder.Entity<MembershipPlan>().HasData(
            new MembershipPlan
            {
                Id = 1,
                Title = "Core",
                Price = 0,
                Duration = 12,
                Badge = "Free Forever",
                Description = "Start your digital fitness journey. Access our article library, training guides and basic tools — completely free, no card required.",
                Features  = "50+ fitness articles & study guides" +
                            "|BMI, calorie & macro calculator" +
                            "|Basic weekly workout templates" +
                            "|Community discussion forum" +
                            "|Mobile-friendly access",
                Limitations = "AI Workout & Diet Coach" +
                              "|Premium video course library" +
                              "|Progress tracking dashboard" +
                              "|Downloadable PDF plans" +
                              "|Conversational AI Chat" +
                              "|Priority support"
            },
            new MembershipPlan
            {
                Id = 2,
                Title = "Pro",
                Price = 9.99m,
                Duration = 1,
                Badge = "Most Popular",
                Description = "The complete digital training toolkit. 20+ structured video courses, a smart AI plan generator, progress tracking — everything you need to hit your goals.",
                Features  = "Everything in Core, plus:" +
                            "|20+ premium video courses (HIIT, Yoga, Calisthenics…)" +
                            "|AI Workout & Diet Plan generator (unlimited)" +
                            "|Progress tracking dashboard" +
                            "|Downloadable PDF plans" +
                            "|Ad-free experience" +
                            "|Email priority support",
                Limitations = "Conversational AI Chat" +
                              "|Dynamic weekly plan re-generation" +
                              "|Premium performance analytics"
            },
            new MembershipPlan
            {
                Id = 3,
                Title = "Elite AI Coach",
                Price = 19.99m,
                Duration = 1,
                Badge = "Best Value",
                Description = "Your personal AI coach, always on. A reactive, conversational AI that adapts your plan weekly, answers any fitness question instantly, and grows with you.",
                Features  = "Everything in Pro, plus:" +
                            "|Conversational AI Chat (ask anything, anytime)" +
                            "|Dynamic weekly plan re-generation" +
                            "|Premium performance analytics dashboard" +
                            "|Priority 1-on-1 email coaching" +
                            "|Early access to new features",
                Limitations = ""
            }
        );

        // ── Seed: Fitness programs ────────────────────────────────────────
        modelBuilder.Entity<FitnessProgram>().HasData(
            new FitnessProgram
            {
                Id = 1, Title = "HIIT Training",
                Description = "High-Intensity Interval Training designed to maximise calorie burn and improve cardiovascular fitness.",
                ImageUrl = "/images/gallery/hit_challenge.jpeg"
            },
            new FitnessProgram
            {
                Id = 2, Title = "Yoga & Mindfulness",
                Description = "Improve flexibility, reduce stress and build mental clarity with guided yoga and mindfulness sessions.",
                ImageUrl = "/images/gallery/yoga.jpeg"
            },
            new FitnessProgram
            {
                Id = 3, Title = "Strength & Conditioning",
                Description = "Progressive resistance training program tailored for all fitness levels.",
                ImageUrl = "/images/gallery/meditation.jpeg"
            }
        );

        // ── Seed: Events ──────────────────────────────────────────────────
        modelBuilder.Entity<Event>().HasData(
            new Event
            {
                Id = 1, Title = "Exam Stress Relief Yoga",
                Date = new DateTime(2026, 3, 25), Location = "APU Campus",
                Description = "De-stress during exam period with a calming yoga session led by our certified instructor.",
                ImageUrl = "/images/events/yoga.jpeg"
            },
            new Event
            {
                Id = 2, Title = "Student Budget Meal Prep",
                Date = new DateTime(2026, 4, 2), Location = "APU Nutrition Lab",
                Description = "Learn how to prepare healthy, balanced meals on a student budget.",
                ImageUrl = "/images/events/nutrition_masterclass.jpeg"
            },
            new Event
            {
                Id = 3, Title = "Inter-Faculty Sports Challenge",
                Date = new DateTime(2026, 4, 10), Location = "APU Sports Hall",
                Description = "Compete against other faculties in a fun multi-sport challenge.",
                ImageUrl = "/images/events/sports_challenge.png"
            },
            new Event
            {
                Id = 4, Title = "K-Pop Dance Fitness",
                Date = new DateTime(2026, 4, 15), Location = "APU Dance Studio",
                Description = "A high-energy dance fitness class featuring popular K-Pop choreography.",
                ImageUrl = "/images/events/dance.jpg"
            },
            new Event
            {
                Id = 5, Title = "Mental Wellness Workshop",
                Date = new DateTime(2026, 4, 20), Location = "APU Lecture Hall",
                Description = "Expert-led workshop covering mindfulness, stress management and sleep hygiene.",
                ImageUrl = "/images/events/mental_health.png"
            },
            new Event
            {
                Id = 6, Title = "APU Campus Run 2026",
                Date = new DateTime(2026, 5, 1), Location = "APU Campus Grounds",
                Description = "Annual campus run open to all students and staff. 3 km and 5 km routes.",
                ImageUrl = "/images/events/running.png"
            }
        );

        // ── Seed: Gallery items ───────────────────────────────────────────
        modelBuilder.Entity<GalleryItem>().HasData(
            new GalleryItem { Id = 1, ImageUrl = "/images/gallery/meditation.jpeg", Caption = "Meditation Session", Category = "yoga" },
            new GalleryItem { Id = 2, ImageUrl = "/images/gallery/yoga.jpeg", Caption = "Yoga Class", Category = "yoga" },
            new GalleryItem { Id = 3, ImageUrl = "/images/gallery/hit_challenge.jpeg", Caption = "HIIT Challenge", Category = "events" }
        );

        // ── Seed: Blog posts ─────────────────────────────────────────────
        modelBuilder.Entity<BlogPost>().HasData(
            new BlogPost
            {
                Id = 1, Title = "5 Science-Backed Nutrition Tips",
                Excerpt = "Fuel your workouts and recovery with evidence-based nutrition strategies used by athletes.",
                Content = "Eating right is as important as training right. Here are five evidence-backed tips: (1) Prioritise protein at every meal, aiming for 1.6–2.2 g per kg of bodyweight. (2) Time carbohydrates around workouts for maximum energy. (3) Don't fear dietary fat — omega-3s support recovery. (4) Stay hydrated — even mild dehydration impairs performance. (5) Plan meals ahead to avoid poor food choices when busy.",
                ImageUrl = "/images/blog/nutra_tips.jpeg", Tags = "Nutrition,Health,Science",
                ReadTimeMinutes = 5, PublishedAt = new DateTime(2026, 1, 10, 0, 0, 0, DateTimeKind.Utc)
            },
            new BlogPost
            {
                Id = 2, Title = "Building Your First Workout Routine",
                Excerpt = "A practical beginner guide to designing a balanced, effective training programme.",
                Content = "Starting from scratch? Here's how to build a solid foundation: (1) Choose compound movements — squats, deadlifts, press, rows. (2) Train 3 days per week with at least one rest day between sessions. (3) Progress gradually — add 5% load or one extra rep each week. (4) Include a warm-up and cool-down. (5) Track your workouts to stay accountable.",
                ImageUrl = "/images/blog/first_workout_routine.jpeg", Tags = "Training,Beginner,Fitness",
                ReadTimeMinutes = 6, PublishedAt = new DateTime(2026, 1, 17, 0, 0, 0, DateTimeKind.Utc)
            },
            new BlogPost
            {
                Id = 3, Title = "Mind & Body: Mental Health and Exercise",
                Excerpt = "How regular physical activity can reduce anxiety, depression and improve cognitive function.",
                Content = "Exercise is one of the most powerful tools for mental health. Studies show 30 minutes of moderate activity three times a week reduces depression symptoms as effectively as medication in mild-to-moderate cases. Exercise releases endorphins, improves sleep quality, boosts self-esteem and reduces cortisol levels. Start small — even a 10-minute walk makes a difference.",
                ImageUrl = "/images/blog/mind_body.jpeg", Tags = "MentalHealth,Wellness,Mindfulness",
                ReadTimeMinutes = 4, PublishedAt = new DateTime(2026, 1, 24, 0, 0, 0, DateTimeKind.Utc)
            },
            new BlogPost
            {
                Id = 4, Title = "Brain Food for Exam Season",
                Excerpt = "Supercharge your study sessions with these memory-boosting foods and meal ideas.",
                Content = "Exam stress is real — but the right food can sharpen your focus. Key foods: blueberries (antioxidants protecting brain cells), fatty fish (omega-3 for memory), dark chocolate (flavonoids boosting blood flow), eggs (choline for neurotransmitters), green tea (L-theanine + caffeine for calm focus). Avoid excessive sugar and ultra-processed snacks that cause energy crashes.",
                ImageUrl = "/images/blog/brain_food.png", Tags = "Nutrition,Students,Brain",
                ReadTimeMinutes = 5, PublishedAt = new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc)
            },
            new BlogPost
            {
                Id = 5, Title = "Calisthenics: Train Anywhere, No Equipment",
                Excerpt = "Build real strength and muscle using only your bodyweight — no gym required.",
                Content = "Calisthenics is the art of using bodyweight as resistance. Key movements: push-ups (chest, triceps, shoulders), pull-ups (back, biceps), dips, squats and lunges, pike presses and handstand progressions. The beauty is that you can train anywhere — your room, a park, or a corridor. Focus on form before volume, then progress to harder variations.",
                ImageUrl = "/images/blog/calisthenic.png", Tags = "Calisthenics,Bodyweight,Training",
                ReadTimeMinutes = 6, PublishedAt = new DateTime(2026, 2, 7, 0, 0, 0, DateTimeKind.Utc)
            },
            new BlogPost
            {
                Id = 6, Title = "Healthy Meals Under RM15",
                Excerpt = "Eating healthy on a student budget is easier than you think. Here are our top picks.",
                Content = "Eating healthy doesn't have to be expensive. Try these budget-friendly meals: (1) Oats with banana and peanut butter — RM3. (2) Egg and vegetable fried rice — RM5. (3) Tuna pasta with olive oil and garlic — RM6. (4) Lentil soup with bread — RM4. (5) Greek yogurt with granola — RM5. Buying in bulk and meal prepping on Sundays saves both time and money.",
                ImageUrl = "/images/blog/budget_meal.png", Tags = "Nutrition,Budget,Students",
                ReadTimeMinutes = 4, PublishedAt = new DateTime(2026, 2, 14, 0, 0, 0, DateTimeKind.Utc)
            },
            new BlogPost
            {
                Id = 7, Title = "Social Fitness: How Group Training Boosts Motivation",
                Excerpt = "Working out with others is scientifically proven to enhance performance and consistency.",
                Content = "Humans are social creatures and training in groups leverages that. Research shows exercising with others increases effort by 200% (the Köhler effect). Group classes create accountability, healthy competition and fun. Join a team sport, fitness class or find a training partner to stay consistent.",
                ImageUrl = "/images/blog/social_fitness.png", Tags = "Community,Motivation,Fitness",
                ReadTimeMinutes = 5, PublishedAt = new DateTime(2026, 2, 18, 0, 0, 0, DateTimeKind.Utc)
            }
        );
    }
}
