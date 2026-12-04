using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Entities;

namespace DalilAcademy.Core.Repository;

public interface IStudentRepository
{

    Task<PageResult<StudentResponseDto>> GetPagesStudentsAsync(int page, int pageSize);
    Task<List<StudentResponseDto>> GetAllAsync();

    Task<Student?> GetByIdAsync(int id);

    Task<StudentDetailsDto> StudentDetailsByIdAsync(int id);
    Task<Student?> GetWithCoursesAsync(int id);

    Task<Student> CreateAsync(Student student);

    Task UpdateAsync(Student student);
    Task<Student?> GetByUserIdAsync(int userId);

    Task<bool> DeleteAsync(int id);
}
