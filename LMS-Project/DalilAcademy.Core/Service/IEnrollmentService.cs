using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.Entities;
namespace DalilAcademy.Core.Service;

public interface IEnrollmentService
{
    Task<EnrollmentResponseDto> EnrollAsync(
        int studentId, int courseId);
    Task<List<EnrollmentDetailsDto>> GetMyCoursesAsync(int userId);
    Task<Enrollment?> GetByIdAsync(int id);
    Task DeleteAsync(int id);
    Task<EnrollmentResponseDto> UpdateAsync(int id, int courseId);
   
}
