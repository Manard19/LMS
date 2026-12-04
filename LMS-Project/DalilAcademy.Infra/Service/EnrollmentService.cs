using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Mappings;
using DalilAcademy.Core.Repository;
using DalilAcademy.Core.Service;
namespace DalilAcademy.Infra.Service;

public class EnrollmentService(
    IStudentRepository students,
    ICourseRepository courses,
    IEnrollmentRepository enrollments)
    : IEnrollmentService
{
    public async Task<List<EnrollmentDetailsDto>> GetMyCoursesAsync(int userId)
    {
        var student = await students.GetByUserIdAsync(userId)
            ?? throw new NotFoundException("Student profile not found.");

        return await enrollments.GetMyCoursesAsync(student.Id);
    }

    public async Task<EnrollmentResponseDto> EnrollAsync(int studentId, int courseId)
    {
        var student = await students.GetByIdAsync(studentId)
            ?? throw new NotFoundException($"Student {studentId} was not found.");

        var course = await courses.GetByIdAsync(courseId)
            ?? throw new NotFoundException($"Course {courseId} was not found.");

    
        await EnsureCourseHasSeatAsync(course);

        var status = course.Price > 0
            ? EnrollmentStatus.Pending
            : EnrollmentStatus.Paid;

        var enrollment = new Enrollment
        {
            StudentId = studentId,
            Student = student,
            CourseId = courseId,
            Course = course,
            EnrolledAt = DateTime.UtcNow,
            Status = status
        };

        await enrollments.CreateAsync(enrollment);

        return enrollment.ToDto();
    }

    public async Task DeleteAsync(int id)
    {
        var enrollment = await enrollments.GetByIdAsync(id)
            ?? throw new NotFoundException($"Enrollment {id} was not found.");

        if (enrollment.Status == EnrollmentStatus.Paid)
        {
            throw new ConflictException(
                "A paid enrollment cannot be deleted.");
        }

        await enrollments.DeleteAsync(enrollment);
    }

    public async Task<EnrollmentResponseDto> UpdateAsync(int id, int courseId)
    {
        var enrollment = await enrollments.GetByIdAsync(id)
            ?? throw new NotFoundException($"Enrollment {id} was not found.");

        if (enrollment.Status == EnrollmentStatus.Paid)
        {
            throw new ConflictException(
                "A paid enrollment cannot be moved to another course.");
        }

        var course = await courses.GetByIdAsync(courseId)
            ?? throw new NotFoundException($"Course {courseId} was not found.");

        enrollment.CourseId = courseId;
        enrollment.Course = course;

        await enrollments.UpdateAsync(enrollment);

        return enrollment.ToDto();
    }

    public async Task<Enrollment?> GetByIdAsync(int id)
    {
        return await enrollments.GetByIdAsync(id);
    }
    public async Task EnsureCourseHasSeatAsync(Course course)
    {
        if (!course.MaxStudents.HasValue)
            return;

        var paidCount = await enrollments.CountPaidByCourseAsync(course.Id);

        if (paidCount >= course.MaxStudents.Value)
        {
            throw new ConflictException(
                $"Course '{course.Title}' is full ({course.MaxStudents} students maximum).");
        }
    }
}
