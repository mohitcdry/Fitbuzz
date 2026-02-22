using FitnessHub.Data;
using FitnessHub.Models;

namespace FitnessHub.Services;

/// <summary>
/// Sandbox payment service that simulates a Khalti/eSewa payment flow.
/// In a production system this would call the actual gateway API.
/// For this prototype it always returns a "success" result and saves
/// the transaction to the database.
/// </summary>
public class PaymentService
{
    private readonly AppDbContext _db;
    private readonly ILogger<PaymentService> _logger;

    public PaymentService(AppDbContext db, ILogger<PaymentService> logger)
    {
        _db = db;
        _logger = logger;
    }

    /// <summary>
    /// Simulates processing a payment for a given registration.
    /// Generates a fake transaction reference, records the payment,
    /// and marks the registration as Active.
    /// Returns the saved Payment entity.
    /// </summary>
    public async Task<Payment> ProcessSandboxPaymentAsync(
        int userId, int registrationId, decimal amount, string method)
    {
        // Generate a fake transaction reference (Khalti-like format)
        var transactionRef = $"FH-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()[..8].ToUpper()}";

        _logger.LogInformation("Sandbox payment processed. Ref: {Ref}", transactionRef);

        // Create payment record
        var payment = new Payment
        {
            UserId = userId,
            RegistrationId = registrationId,
            Amount = amount,
            Method = method,
            TransactionRef = transactionRef,
            Status = "Success",
            PaidAt = DateTime.UtcNow
        };

        _db.Payments.Add(payment);

        // Activate the registration
        var registration = await _db.Registrations.FindAsync(registrationId);
        if (registration != null)
        {
            registration.Status = "Active";
        }

        await _db.SaveChangesAsync();
        return payment;
    }
}
