using Microsoft.AspNetCore.Mvc;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Services;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly SubmissionService _submissionService;

    public SubmissionsController(SubmissionService submissionService)
    {
        _submissionService = submissionService;
    }

    [HttpPost]
    public async Task<ActionResult<SubmissionDto>> CreateSubmission([FromBody] CreateSubmissionDto dto)
    {
        try
        {
            var submission = await _submissionService.CreateSubmissionAsync(dto);
            return Created(string.Empty, submission);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{idSubmission}/grade")]
    public async Task<ActionResult<SubmissionDto>> GradeSubmission(
        [FromRoute] int idSubmission,
        [FromBody] GradeSubmissionDto dto)
    {
        try
        {
            var submission = await _submissionService.GradeSubmissionAsync(idSubmission, dto);
            return Ok(submission);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{idSubmission}")]
    public async Task<IActionResult> DeleteSubmission([FromRoute] int idSubmission)
    {
        try
        {
            await _submissionService.DeleteSubmissionAsync(idSubmission);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}