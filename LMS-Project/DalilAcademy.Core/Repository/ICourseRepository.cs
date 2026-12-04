using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.Entities;

namespace DalilAcademy.Core.Repository;

public interface ICourseRepository
{
    Task<List<CoursesWithSummary>> GetAllWithEnrollmentsAsync();
    Task<int> GetCountAsync();
    Task<List<CourseResponseDto>> GetAllAsync(decimal? min, decimal? max);

    Task<Course?> GetByIdAsync(int id);

    Task<Course> CreateAsync(Course course);

    Task UpdateAsync(Course course);

    Task<bool> DeleteAsync(int id);
    Task<PageResult<CourseResponseDto>> GetPagesAsync(int page, int pageSize);


}