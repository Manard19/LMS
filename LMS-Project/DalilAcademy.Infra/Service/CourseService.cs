using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
using DalilAcademy.Core.Storage;
using DalilAcademy.Infra.Repository;
using FluentValidation;
using static System.Net.Mime.MediaTypeNames;

namespace DalilAcademy.Infra.Service;

public class CourseService(
    ICourseRepository courseRepository,
    IValidator<CreateCourseDto> createValidator,
    IValidator<UpdateCourseDto> updateValidator,
     IEnrollmentRepository enrollmentRepository,
    IImageService imageService)
    : ICourseService
{
    public async Task<List<StudentResponseDto>> GetPaidStudentsAsync(int courseId)
    {
        _ = await courseRepository.GetByIdAsync(courseId)
            ?? throw new NotFoundException($"Course {courseId} was not found.");

        return await enrollmentRepository.GetPaidStudentsByCourseAsync(courseId);
    }
    public async Task<List<CoursesWithSummary>> GetAllWithEnrollmentsAsync()
    {
        return await courseRepository.GetAllWithEnrollmentsAsync();
    }
    public async Task<int> GetCountAsync()
    {
        return await courseRepository.GetCountAsync();
    }

    public Task<PageResult<CourseResponseDto>> GetPagesAsync(int page, int pageSize)
    {
        return courseRepository.GetPagesAsync(page, pageSize);
    }

    public Task<List<CourseResponseDto>> GetAllAsync(decimal? min, decimal? max)
    {
        var courses =  courseRepository.GetAllAsync(min, max);
        return courses;
    }

    public async Task<CourseResponseDto> GetByIdAsync(int id)
    {
        var course = await courseRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Course {id} was not found.");   // → 404

        return course.ToDto();
    }

    public async Task<CourseResponseDto> CreateAsync(CreateCourseDto dto)
    {
        await createValidator.ValidateAndThrowAsync(dto);                    // → 400

        var course = dto.ToEntity();
        var created = await courseRepository.CreateAsync(course);           // duplicate title → 409

        return created.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateCourseDto dto)
    {
        await updateValidator.ValidateAndThrowAsync(dto);
        var course = await courseRepository.GetByIdAsync(id)
        ?? throw new NotFoundException($"Course {id} was not found.");
        var oldImage = course.ImageUrl;
        course.Title = dto.Title; course.Price = dto.Price; course.ImageUrl = dto.ImageUrl;
        await courseRepository.UpdateAsync(course); // 1. database first (saves inside)
        if (oldImage != dto.ImageUrl)
            imageService.DeleteCourseImg(oldImage);                   // duplicate title → 409
        ///

        ///
    }

    public async Task DeleteAsync(int id)
    {
        var course = await courseRepository.GetByIdAsync(id)
            ?? throw new NotFoundException($"Course {id} was not found.");

        await courseRepository.DeleteAsync(id);

        imageService.DeleteCourseImg(course.ImageUrl);
    }
}
