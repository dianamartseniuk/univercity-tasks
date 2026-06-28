using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Services;

public class SubmissionService
{
    private readonly UniversityTasksDbContext _context;

    public SubmissionService(UniversityTasksDbContext context)
    {
        _context = context;
    }

    public async Task<bool> StudentExistsAsync(int idStudent)
    {
        return await _context.Students
            .AsNoTracking()
            .AnyAsync(s => s.StudentId == idStudent);
    }

    public async Task<bool> StudentIsActiveAsync(int idStudent)
    {
        return await _context.Students
            .AsNoTracking()
            .AnyAsync(s => s.StudentId == idStudent && s.IsActive);
    }

    public async Task<bool> AssignmentExistsAsync(int idAssignment)
    {
        return await _context.Assignments
            .AsNoTracking()
            .AnyAsync(a => a.AssignmentId == idAssignment);
    }

    public async Task<bool> AssignmentIsPublishedAsync(int idAssignment)
    {
        return await _context.Assignments
            .AsNoTracking()
            .AnyAsync(a => a.AssignmentId == idAssignment && a.IsPublished);
    }

    public async Task<bool> StudentIsEnrolledAsync(int idStudent, int idCourse)
    {
        return await _context.Enrollments
            .AsNoTracking()
            .AnyAsync(e =>
                e.StudentId == idStudent &&
                e.CourseId == idCourse &&
                (e.Status == "Active" || e.Status == "Completed"));
    }

    public async Task<bool> SubmissionAlreadyExistsAsync(int idStudent, int idAssignment)
    {
        return await _context.Submissions
            .AsNoTracking()
            .AnyAsync(s =>
                s.StudentId == idStudent &&
                s.AssignmentId == idAssignment);
    }

    public bool IsValidRepositoryUrl(string? repositoryUrl)
    {
        return !string.IsNullOrWhiteSpace(repositoryUrl)
            && repositoryUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<SubmissionDto> CreateSubmissionAsync(CreateSubmissionDto dto)
    {
        if (!IsValidRepositoryUrl(dto.RepositoryUrl))
        {
            throw new ArgumentException("RepositoryUrl cannot be empty and must start with https://.");
        }

        if (!await StudentExistsAsync(dto.StudentId))
        {
            throw new KeyNotFoundException("Student was not found.");
        }

        if (!await StudentIsActiveAsync(dto.StudentId))
        {
            throw new ArgumentException("Student is not active.");
        }

        if (!await AssignmentExistsAsync(dto.AssignmentId))
        {
            throw new KeyNotFoundException("Assignment was not found.");
        }

        if (!await AssignmentIsPublishedAsync(dto.AssignmentId))
        {
            throw new ArgumentException("Assignment is not published.");
        }

        var assignment = await _context.Assignments
            .FirstAsync(a => a.AssignmentId == dto.AssignmentId);

        if (!await StudentIsEnrolledAsync(dto.StudentId, assignment.CourseId))
        {
            throw new ArgumentException("Student is not enrolled in the course for this assignment.");
        }

        if (await SubmissionAlreadyExistsAsync(dto.StudentId, dto.AssignmentId))
        {
            throw new InvalidOperationException("Student has already submitted this assignment.");
        }

        var status = assignment.IsOverdue(DateTime.UtcNow)
            ? "Late"
            : "Submitted";

        var submission = new Submission
        {
            StudentId = dto.StudentId,
            AssignmentId = dto.AssignmentId,
            RepositoryUrl = dto.RepositoryUrl,
            Status = status,
            Score = null,
            Feedback = null
        };

        _context.Submissions.Add(submission);
        await _context.SaveChangesAsync();

        return new SubmissionDto
        {
            SubmissionId = submission.SubmissionId,
            AssignmentId = submission.AssignmentId,
            AssignmentTitle = submission.Assignment.Title,
            RepositoryUrl = submission.RepositoryUrl,
            Status = submission.Status,
            Score = submission.Score,
            Feedback = submission.Feedback
        };
    }

    public async Task<SubmissionDto> GradeSubmissionAsync(int idSubmission, GradeSubmissionDto dto)
    {
        var submission = await _context.Submissions
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(s => s.SubmissionId == idSubmission);

        if (submission is null)
        {
            throw new KeyNotFoundException("Submission was not found.");
        }

        if (dto.Score < 0)
        {
            throw new ArgumentException("Score cannot be less than 0.");
        }

        if (dto.Score > submission.Assignment.MaxPoints)
        {
            throw new ArgumentException("Score cannot be greater than assignment max points.");
        }

        submission.Score = dto.Score;
        submission.Feedback = dto.Feedback;
        submission.Status = "Graded";

        await _context.SaveChangesAsync();

        return new SubmissionDto
        {
            SubmissionId = submission.SubmissionId,
            AssignmentId = submission.AssignmentId,
            AssignmentTitle = submission.Assignment.Title,
            RepositoryUrl = submission.RepositoryUrl,
            Status = submission.Status,
            Score = submission.Score,
            Feedback = submission.Feedback
        };
    }

    public async Task DeleteSubmissionAsync(int idSubmission)
    {
        var submission = await _context.Submissions
            .FirstOrDefaultAsync(s => s.SubmissionId == idSubmission);

        if (submission is null)
        {
            throw new KeyNotFoundException("Submission was not found.");
        }

        if (submission.Status == "Graded")
        {
            throw new ArgumentException("Graded submission cannot be deleted.");
        }

        _context.Submissions.Remove(submission);
        await _context.SaveChangesAsync();
    }
}