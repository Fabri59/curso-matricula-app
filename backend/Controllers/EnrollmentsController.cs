using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using backend.DTOs;  // ← Agrega esta línea

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EnrollmentsController : ControllerBase
{
    private readonly AppDbContext _context;

    public EnrollmentsController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public async Task<IActionResult> Enroll(EnrollmentDto enrollmentDto)
    {
        // Verificar si ya está inscrito
        var existingEnrollment = await _context.Enrollments
            .FirstOrDefaultAsync(e => e.UserId == enrollmentDto.UserId && e.CourseId == enrollmentDto.CourseId);
        
        if (existingEnrollment != null)
        {
            return BadRequest("El usuario ya está inscrito en este curso");
        }

        var enrollment = new Enrollment
        {
            UserId = enrollmentDto.UserId,
            CourseId = enrollmentDto.CourseId,
            EnrolledAt = DateTime.UtcNow,
            Progress = 0,
            IsCompleted = false
        };

        _context.Enrollments.Add(enrollment);
        await _context.SaveChangesAsync();

        return Ok(enrollment);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserEnrollments(int userId)
    {
        var enrollments = await _context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.UserId == userId)
            .Select(e => new
            {
                e.Id,
                e.CourseId,
                e.Progress,
                e.IsCompleted,
                e.EnrolledAt,
                Course = new
                {
                    e.Course.Title,
                    e.Course.Description,
                    e.Course.Instructor,
                    e.Course.Duration,
                    e.Course.Level,
                    e.Course.Category
                }
            })
            .ToListAsync();

        return Ok(enrollments);
    }

    [HttpPut("{id}/progress")]
    public async Task<IActionResult> UpdateProgress(int id, [FromBody] int progress)
    {
        var enrollment = await _context.Enrollments.FindAsync(id);
        
        if (enrollment == null)
            return NotFound();

        enrollment.Progress = progress;
        enrollment.IsCompleted = progress >= 100;
        if (enrollment.IsCompleted)
            enrollment.CompletedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        
        return Ok(enrollment);
    }
}