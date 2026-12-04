using DalilAcademy.Core.Entities;

namespace DalilAcademy.Core.DTOs.Enrollments;

// Lecture 6: flat output DTO — student and course names, no nested entities
public record EnrollmentResponseDto(
    int Id,
    int StudentId,
    string StudentName,
    int CourseId,
    string CourseTitle,
    DateTime EnrolledAt,
    EnrollmentStatus Status);
public record EnrollmentDetailsDto(
    int CourseId,
    string CourseTitle,
    string InstructorName,
    DateTime EnrolledAt);
public record EnrollmentsSummary(
    int StudentId,
    string StudentName,
    string Email,
    DateTime EnrolledAt);
public record CoursesWithSummary(
      int Id,
      string Title,
      decimal Price,
      string? InstructorName,
      string ImageUrl,
      List<EnrollmentsSummary> EnrollmentsSummaries
    );
public record UpdateEnrollmentDto(int CourseId);
