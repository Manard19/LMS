using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Courses;
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.DTOs.Students;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Service;
using DalilAcademy.Core.Storage;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DalilAcademy.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController(
    ICourseService courseService,
    IImageService images,
    IEnrollmentService enrollmentService)
    : ControllerBase
{
    [HttpGet("CoursesWithEnrollments")]
    public async Task<ActionResult<List<CoursesWithSummary>>> GetAllWithEnrollments()
    {
        return Ok(await courseService.GetAllWithEnrollmentsAsync());
    }

    [HttpGet("count")]
    public async Task<ActionResult<int>> GetCount()
    {
        return Ok(await courseService.GetCountAsync());
    }

    // Paid students of a course · 404 unknown course
    [HttpGet("{courseId:int}/students")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<List<StudentResponseDto>>> GetPaidStudents(int courseId)
    {
        return Ok(await courseService.GetPaidStudentsAsync(courseId));
    }

    [HttpGet("pages")]
    public async Task<ActionResult<PageResult<CourseResponseDto>>> GetPages(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 50);
        return Ok(await courseService.GetPagesAsync(page, pageSize));
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<List<CourseResponseDto>>> GetAll(
        [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice)
    {
        return Ok(await courseService.GetAllAsync(minPrice, maxPrice));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<CourseResponseDto>> GetById(int id)
        => Ok(await courseService.GetByIdAsync(id));

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<CourseResponseDto>> Create(CreateCourseDto dto)
    {
        var created = await courseService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            created);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Update(int id, UpdateCourseDto dto)
    {
        await courseService.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(int id)
    {
        await courseService.DeleteAsync(id);
        return NoContent();
    }

    [HttpPost("upload-image")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult> UploadImage(IFormFile file)
    {
        await using var stream = file.OpenReadStream();
        var url = await images.SaveCourseImgAsync(stream, file.FileName, file.Length);
        return Ok(new { imageUrl = url });
    }
}