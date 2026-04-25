using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _context;
    
    public CoursesController(AppDbContext context)
    {
        _context = context;
    }
    
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Course>>> GetCourses(
        [FromQuery] string? category, 
        [FromQuery] string? level)
    {
        var query = _context.Courses.AsQueryable();
        
        if (!string.IsNullOrEmpty(category))
            query = query.Where(c => c.Category.Contains(category));
            
        if (!string.IsNullOrEmpty(level))
            query = query.Where(c => c.Level == level);
            
        return await query.ToListAsync();
    }
    
    [HttpGet("{id}")]
    public async Task<ActionResult<Course>> GetCourse(int id)
    {
        var course = await _context.Courses
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(c => c.Id == id);
        
        if (course == null)
            return NotFound();
            
        return course;
    }
    
    [HttpPost]
    public async Task<ActionResult<Course>> CreateCourse(Course course)
    {
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();
        
        return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
    }
    
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCourse(int id, Course course)
    {
        if (id != course.Id)
            return BadRequest();
            
        _context.Entry(course).State = EntityState.Modified;
        
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await _context.Courses.AnyAsync(c => c.Id == id))
                return NotFound();
            throw;
        }
        
        return NoContent();
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCourse(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null)
            return NotFound();
            
        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        
        return NoContent();
    }
}