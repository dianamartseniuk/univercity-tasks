namespace UniversityTasksDbFirstApi.DTOs;

public class EnrollmentDto
{
    public int CourseId { get; set; }
    public string CourseCode { get; set; } = null!;
    public string CourseName { get; set; } = null!;
    public string Status { get; set; } = null!;
}