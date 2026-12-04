using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Repository;
using DalilAcademy.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DalilAcademy.Infra.Repository;

public class EnrollmentRepository(AppDbContext db)
    : IEnrollmentRepository
{
    public async Task<int> CountPaidByCourseAsync(int courseId)
    {
        return await db.Enrollments
            .CountAsync(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Paid);
    }
    public async Task<List<StudentResponseDto>> GetPaidStudentsByCourseAsync(int courseId)
    {
        return await db.Enrollments
            .Where(e => e.CourseId == courseId && e.Status == EnrollmentStatus.Paid)
            .OrderBy(e => e.Student!.FullName)
            .Select(e => new StudentResponseDto(
                e.Student!.Id,
                e.Student.FullName,
                e.Student.Email))         
            .ToListAsync();
    }
    public async Task<List<EnrollmentDetailsDto>> GetMyCoursesAsync(int studentId)
    {
        return await db.Enrollments
            .Where(e => e.StudentId == studentId && e.Status == EnrollmentStatus.Paid)
            .Select(e => new EnrollmentDetailsDto(
                e.CourseId,
                e.Course!.Title,
                e.Course!.Instructor!.FullName,
                e.EnrolledAt))
            .ToListAsync();
    }
    public async Task<Enrollment> CreateAsync(Enrollment enrollment)

    {
        try
        {
            db.Enrollments.Add(enrollment);
            await db.SaveChangesAsync();

            return enrollment;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            })
        {
            // unique index (StudentId, CourseId) → 409
            throw new ConflictException(
                "This student is already enrolled in this course.");
        }
    }
    public async Task<Enrollment?> GetByIdAsync(int id)
    {
        return await db.Enrollments
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task DeleteAsync(Enrollment enrollment)
    {
        db.Enrollments.Remove(enrollment);
        await db.SaveChangesAsync();
    }
    public async Task UpdateAsync(Enrollment enrollment)
    {
        await db.SaveChangesAsync();
    }
}
