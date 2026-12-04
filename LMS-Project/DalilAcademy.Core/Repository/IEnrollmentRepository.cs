
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Entities;

namespace DalilAcademy.Core.Repository;

public interface IEnrollmentRepository
{
    Task<Enrollment> CreateAsync(Enrollment enrollment);
    Task<List<EnrollmentDetailsDto>> GetMyCoursesAsync(int studentId);
    Task<Enrollment?> GetByIdAsync(int id);
    Task DeleteAsync(Enrollment enrollment);
    Task UpdateAsync(Enrollment enrollment);
    Task<List<StudentResponseDto>> GetPaidStudentsByCourseAsync(int courseId);
    Task<int> CountPaidByCourseAsync(int courseId);

}
