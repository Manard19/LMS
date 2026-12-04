using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Enrollments;

namespace DalilAcademy.Core.Service;

public interface IPaymentService
{
    Task<PaymentResponseDto> CreatePaymentAsync(int enrollmentId);

    Task<EnrollmentResponseDto> CapturePaymentAsync(int enrollmentId);
}