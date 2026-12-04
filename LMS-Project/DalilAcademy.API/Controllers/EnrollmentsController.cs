using DalilAcademy.Core.DTOs;
using DalilAcademy.Core.DTOs.Enrollments;
using DalilAcademy.Core.Entities;
using DalilAcademy.Core.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DalilAcademy.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController(
    IEnrollmentService enrollmentService,
    IPaymentService paymentService)
    : ControllerBase
{
    [Authorize(Roles = Roles.Student)]
    [HttpGet("me")]
    public async Task<IActionResult> GetMyCourses()
    {
        var userId = int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        return Ok(await enrollmentService.GetMyCoursesAsync(userId));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost]
    public async Task<ActionResult<EnrollmentResponseDto>> Enroll(
        CreateEnrollmentDto dto)
    {
        var enrollment = await enrollmentService.EnrollAsync(
            dto.StudentId,
            dto.CourseId);

        return StatusCode(StatusCodes.Status201Created, enrollment);
    }
    [Authorize(Roles = Roles.Admin)]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        await enrollmentService.DeleteAsync(id);

        return NoContent();
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPut("{id}")]
    public async Task<ActionResult<EnrollmentResponseDto>> Update(
        int id,
        UpdateEnrollmentDto dto)
    {
        var enrollment = await enrollmentService.UpdateAsync(
            id,
            dto.CourseId);

        return Ok(enrollment);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("{id}/pay")]
    public async Task<ActionResult<PaymentResponseDto>> CreatePayment(int id)
    {
        return Ok(await paymentService.CreatePaymentAsync(id));
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost("{id}/capture")]
    public async Task<ActionResult<EnrollmentResponseDto>> CapturePayment(int id)
    {
        return Ok(await paymentService.CapturePaymentAsync(id));
    }
}