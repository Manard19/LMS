using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Exceptions;
using DalilAcademy.Core.Repository;
using DalilAcademy.Infra.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace DalilAcademy.Infra.Repository;

public class EfCourseRepository(AppDbContext db)
    : ICourseRepository
{
    public async Task<List<CoursesWithSummary>> GetAllWithEnrollmentsAsync()
    {
        return await db.Courses
            .AsNoTracking()
            .Select(c => new CoursesWithSummary(
                c.Id,
                c.Title,
                c.Price,
                c.Instructor!.FullName,
                c.ImageUrl,
                c.Enrollments
                    .Select(e => new EnrollmentsSummary(
                        e.StudentId,
                        e.Student!.FullName,
                        e.Student.Email,
                        e.EnrolledAt))
                    .ToList()))
            .ToListAsync();
    }

    public async Task<int>GetCountAsync()
    {
        return await db.Courses.CountAsync();
    }
    public async Task<List<CourseResponseDto>> GetAllAsync(decimal? min , decimal? max)
    {
        var query =  db.Courses.AsNoTracking();
        if(min.HasValue)
            query = query.Where(c => c.Price >= min.Value);
        if(max.HasValue)
            query = query.Where(c => c.Price <= max.Value);

        return await query
            .Select(c => new CourseResponseDto(c.Id, c.Title, c.Price, c.Instructor!.FullName, c.ImageUrl))
            .ToListAsync();
    }
    public async Task <PageResult<CourseResponseDto>> GetPagesAsync(int page , int pageSize)
    {
        var count = await db.Courses.CountAsync();
        var items = await db.Courses.OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new CourseResponseDto(c.Id, c.Title, c.Price, c.Instructor!.FullName, c.ImageUrl))
            .ToListAsync();
        return new PageResult<CourseResponseDto>(items, count, page, pageSize);

    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        return await db.Courses
            .Include(c => c.Instructor)
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<Course> CreateAsync(Course course)
    {
        try
        {
            db.Courses.Add(course);
            await db.SaveChangesAsync();

            // Load the instructor so the response can show InstructorName
            await db.Entry(course).Reference(c => c.Instructor).LoadAsync();

            return course;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            })
        {
            throw new ConflictException(
                "A course with this title already exists.");
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.ForeignKeyViolation
            })
        {
            throw new NotFoundException(
                $"Instructor {course.InstructorId} was not found.");
        }
    }

    public async Task UpdateAsync(Course course)
    {
        try
        {
            db.Courses.Update(course);
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is PostgresException
            {
                SqlState: PostgresErrorCodes.UniqueViolation
            })
        {
            throw new ConflictException(
                "A course with this title already exists.");
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var course = await db.Courses.FindAsync(id);

        if (course is null)
            return false;

        db.Courses.Remove(course);
        await db.SaveChangesAsync();

        return true;
    }
}
