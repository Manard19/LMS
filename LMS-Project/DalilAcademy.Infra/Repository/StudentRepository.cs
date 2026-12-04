using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Repository;
using DalilAcademy.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DalilAcademy.Infra.Repository;

public class StudentRepository(AppDbContext db)
    : IStudentRepository

{
    public async Task<Student?> GetByUserIdAsync(int userId)
    {
        return await db.Students
            .FirstOrDefaultAsync(s => s.UserId == userId);
    }
    public async Task<StudentDetailsDto?> StudentDetailsByIdAsync(int id)
    {

        return await db.Students
            .AsNoTracking()
            .Where(s => s.Id == id)
            .Select(s => new StudentDetailsDto(
                s.Id,
                s.FullName,
                s.Email,
                s.Enrollments
                    .Select(e => new EnrollmentDetailsDto(
                        e.CourseId,
                        e.Course!.Title,
                        e.Course!.Instructor!.FullName,
                        e.EnrolledAt))
                    .ToList()))
            .FirstOrDefaultAsync();
    }
    public async Task<PageResult<StudentResponseDto>> GetPagesStudentsAsync(int page, int pageSize)

    {
        var query = db.Students.AsNoTracking();
        var totalCount = await query.CountAsync();
        var items = await query.OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new StudentResponseDto(s.Id, s.FullName, s.Email))
            .ToListAsync();
        return new PageResult<StudentResponseDto>(items, totalCount, page, pageSize);
    }
    public async Task<List<StudentResponseDto>> GetAllAsync()
    {
        return await db.Students
            .Select(s => new StudentResponseDto(s.Id, s.FullName, s.Email))
            .ToListAsync();
    }
    
    public async Task<Student?> GetByIdAsync(int id)
    {
        return await db.Students.FindAsync(id);
    }


    // Lecture 5 bonus: Include + ThenInclude
    public async Task<Student?> GetWithCoursesAsync(int id)
    {
        return await db.Students
            .Include(s => s.Enrollments)
                .ThenInclude(e => e.Course)
                    .ThenInclude(c => c!.Instructor)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    public async Task<Student> CreateAsync(Student student)
    {
        try
        {
            db.Students.Add(student);
            await db.SaveChangesAsync();

            return student;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            })
        {
            throw new ConflictException(
                "A student with this email already exists.");
        }
    }

    public async Task UpdateAsync(Student student)
    {
        try
        {
            db.Students.Update(student);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            })
        {
            throw new ConflictException(
                "A student with this email already exists.");
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var student = await db.Students.FindAsync(id);

        if (student is null)
            return false;

        db.Students.Remove(student);
        await db.SaveChangesAsync();

        return true;
    }
}
