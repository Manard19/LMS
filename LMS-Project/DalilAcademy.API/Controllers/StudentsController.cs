
using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Service;
using DalilAcademy.Infra.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DalilAcademy.API.Controllers;

// Lab 6: zero try/catch blocks — errors go to GlobalExceptionHandler
[Authorize(Roles = Roles.Admin)]
[ApiController]
[Route("api/[controller]")]
public class StudentsController(IStudentService studentService)
    : ControllerBase
{
    [Authorize(Roles = Roles.Student)]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!
        );

        var student = await studentService.GetMyProfileAsync(userId);

        return Ok(student);
    }

    [HttpGet("{id}/details")]
    public async Task<ActionResult<StudentDetailsDto>> GetDetails(int id)
    {
        return Ok(await studentService.GetDetailsAsync(id));
    }

    [HttpGet("pages")]
    public async Task<ActionResult<PageResult<StudentResponseDto>>> GetPages(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);

        return Ok(await studentService.GetPagesStudentsAsync(page, pageSize));
    }

    [HttpGet]
    public async Task<ActionResult<List<StudentResponseDto>>> GetAll()
        => Ok(await studentService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<StudentResponseDto>> GetById(int id)
        => Ok(await studentService.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<StudentResponseDto>> Create(CreateStudentDto dto)
    {
        var created = await studentService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateStudentDto dto)
    {
        await studentService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await studentService.DeleteAsync(id);
        return NoContent();
    }

    // Lecture 5 bonus: all courses a student is enrolled in (Include + ThenInclude)
    [HttpGet("{id:int}/courses")]
    public async Task<ActionResult<List<CourseResponseDto>>> GetCourses(int id)
        => Ok(await studentService.GetCoursesAsync(id));
}
