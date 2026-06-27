using Microsoft.AspNetCore.Mvc;
using UniversityTasksDbFirstApi.Data;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly UniversityTasksDbContext _context;

    public CoursesController(UniversityTasksDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<CourseDto>>> GetCourses([FromQuery] bool activeOnly = true)
    {
        var query = _context.Courses.AsNoTracking();

        if (activeOnly)
        {
            query = query.Where(c => c.IsActive);
        }

        var courses = await query
            .Select(c => new CourseDto
            {
                CourseId = c.CourseId,
                Code = c.Code,
                Name = c.Name,
                EctsCredits = c.Credits,
                AssignmentCount = c.Assignments.Count()
            })
            .ToListAsync();

        return Ok(courses);
    }

    [HttpGet("{idCourse}/assignments")]
    public async Task<ActionResult<List<AssignmentDto>>> GetAssignmentForCourse([FromRoute] int idCourse, [FromQuery] bool publishedOnly = true)
    {
        var query = _context.Courses.AsNoTracking();

        var courseExists = await _context.Courses
            .AsNoTracking()
            .AnyAsync(c => c.CourseId == idCourse);

        if (!courseExists)
        {
            return NotFound();
        }

        var assignmentsQuery = _context.Assignments
            .AsNoTracking()
            .Where(a => a.CourseId == idCourse);

        if (publishedOnly)
        {
            assignmentsQuery = assignmentsQuery.Where(a => a.IsPublished);
        }

        var assignments = await assignmentsQuery
            .Select(a => new AssignmentDto
            {
                AssignmentId = a.AssignmentId,
                Title = a.Title,
                DueDate = a.DueDate,
                MaxPoints = a.MaxPoints,
                IsPublished = a.IsPublished,
                SubmissionCount = a.Submissions.Count()
            })
            .ToListAsync();
        
        return Ok(assignments);
    }
}