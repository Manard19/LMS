using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using Microsoft.Extensions.Options;

namespace DalilAcademy.Infra.Service;

public class PaymentService(
    IEnrollmentRepository enrollments,
    ICourseRepository courses,
    IPaymentRepository payments,
    IPaymentGateway paymentGateway,
    IOptions<PayPalSettings> options)
    : IPaymentService
{
    private readonly PayPalSettings settings = options.Value;

    public async Task<PaymentResponseDto> CreatePaymentAsync(int enrollmentId)
    {
        var enrollment = await enrollments.GetByIdAsync(enrollmentId)
            ?? throw new NotFoundException(
                $"Enrollment {enrollmentId} was not found.");

        if (enrollment.Status == EnrollmentStatus.Paid)
        {
            throw new ConflictException(
                "This enrollment has already been paid.");
        }

        var course = await courses.GetByIdAsync(enrollment.CourseId)
            ?? throw new NotFoundException(
                $"Course {enrollment.CourseId} was not found.");

        decimal amount = Math.Round(
            course.Price * settings.JodToUsdRate,
            
            MidpointRounding.AwayFromZero);

        var (orderId, approvalUrl) =
            await paymentGateway.CreateOrderAsync(amount);

        var payment = new Payment
        {
            EnrollmentId = enrollmentId,
            Amount = amount,
            Currency = "USD",
            PayPalOrderId = orderId,
            Status = PaymentStatus.Created,
            CreatedAt = DateTime.UtcNow
        };

        await payments.CreateAsync(payment);

        return new PaymentResponseDto(
            payment.Id,
            payment.PayPalOrderId,
            payment.Amount,
            payment.Currency,
            approvalUrl);
    }

    public async Task<EnrollmentResponseDto> CapturePaymentAsync(int enrollmentId)
    {
        // 404: unknown enrollment
        var enrollment = await enrollments.GetByIdAsync(enrollmentId)
            ?? throw new NotFoundException(
                $"Enrollment {enrollmentId} was not found.");

        if (enrollment.Status == EnrollmentStatus.Paid)
        {
            throw new ConflictException(
                "This enrollment has already been paid.");
        }

        var payment = await payments.GetLatestCreatedAsync(enrollmentId)
            ?? throw new InvalidException("Call /pay first.");

      
        if (DateTime.UtcNow >= payment.CreatedAt.AddHours(3))
        {
            payment.Status = PaymentStatus.Failed;
            await payments.UpdateAsync(payment);

            throw new PaymentFailedException(
                "The order expired. Call /pay again.");
        }

        // 400: not approved yet, already captured, or declined
        bool captured = await paymentGateway.CaptureOrderAsync(
            payment.PayPalOrderId);

        if (!captured)
        {
            payment.Status = PaymentStatus.Failed;
            await payments.UpdateAsync(payment);

            throw new PaymentFailedException(
                "PayPal did not complete the payment. " +
                "Approve the order first, or call /pay again.");
        }

        payment.Status = PaymentStatus.Completed;
        payment.PaidAt = DateTime.UtcNow;
        enrollment.Status = EnrollmentStatus.Paid;

        await payments.UpdateAsync(payment);

        return enrollment.ToDto();
    }
}