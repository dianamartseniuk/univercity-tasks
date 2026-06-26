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
}