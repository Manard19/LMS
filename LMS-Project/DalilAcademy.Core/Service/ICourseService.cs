using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.DTOs.Students;

namespace DalilAcademy.Core.Service;

// Lecture 6: the service speaks DTOs and throws exceptions instead of returning null/bool
public interface ICourseService
{
    Task<List<StudentResponseDto>> GetPaidStudentsAsync(int courseId);
    Task<List<CoursesWithSummary>> GetAllWithEnrollmentsAsync();
    Task<List<CourseResponseDto>> GetAllAsync(decimal? min, decimal? max);
    Task<int> GetCountAsync();
    Task<CourseResponseDto> GetByIdAsync(int id);

    Task<CourseResponseDto> CreateAsync(CreateCourseDto dto);

    Task UpdateAsync(int id, UpdateCourseDto dto);

    Task DeleteAsync(int id);
    Task<PageResult<CourseResponseDto>> GetPagesAsync(int page, int pageSize);
}
