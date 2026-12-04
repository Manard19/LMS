using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using DalilAcademy.Infra.Repository;
using FluentValidation;

namespace DalilAcademy.Infra.Service;

public class StudentService(
    IStudentRepository studentRepository,
    IValidator<CreateStudentDto> createValidator,
    IValidator<UpdateStudentDto> updateValidator)
    : IStudentService
{
    public async Task<StudentDetailsDto> GetMyProfileAsync(int userId)
    {
        var student = await studentRepository.GetByUserIdAsync(userId);

        if (student == null)
        {
            throw new NotFoundException("Student profile not found.");
        }

        return await studentRepository.StudentDetailsByIdAsync(student.Id);
    }
    public Task<PageResult<StudentResponseDto>> GetPagesStudentsAsync(int page, int pageSize)
    {
        return studentRepository.GetPagesStudentsAsync(page, pageSize);
    }

    public Task<List<StudentResponseDto>> GetAllAsync()
    {
        var students = studentRepository.GetAllAsync();
        return students;
    }
    public async Task<StudentDetailsDto?> GetDetailsAsync(int id)
    {
        var student = await studentRepository.StudentDetailsByIdAsync(id);
        if (student is null)
            throw new NotFoundException($"Student {id} was not found.");  // 404
        return student;
    }

    public async Task<StudentResponseDto> GetByIdAsync(int id)
    {
        var student = await studentRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Student {id} was not found.");  // 404

        return student.ToDto();
    }

    public async Task<StudentResponseDto> CreateAsync(CreateStudentDto dto)
    {
        await createValidator.ValidateAndThrowAsync(dto);                    //  400

        var student = dto.ToEntity();
        var created = await studentRepository.CreateAsync(student);         // duplicate email → 409

        return created.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateStudentDto dto)
    {
        await updateValidator.ValidateAndThrowAsync(dto);                    //  400

        var student = await studentRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Student {id} was not found.");  //  404

        student.UpdateFromDto(dto);

        await studentRepository.UpdateAsync(student);                       // duplicate email → 409
    }

    public async Task DeleteAsync(int id)
    {
        if (!await studentRepository.DeleteAsync(id))
            throw new NotFoundException($"Student {id} was not found.");     //  404
    }

    // Lecture 5 bonus
    public async Task<List<CourseResponseDto>> GetCoursesAsync(int id)
    {
        var student = await studentRepository.GetWithCoursesAsync(id)
            ?? throw new NotFoundException($"Student {id} was not found.");  //  404

        return student.Enrollments
            .Where(e => e.Course is not null)
            .Select(e => e.Course!.ToDto())
            .ToList();
    }
}
