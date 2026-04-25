using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class Course
{
    public int Id { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    [Required]
    public string Category { get; set; } = string.Empty;
    
    [Required]
    public string Level { get; set; } = string.Empty; // Beginner, Intermediate, Advanced
    
    public string Instructor { get; set; } = string.Empty;
    
    public int Duration { get; set; } // Hours
    
    public decimal Price { get; set; }
    
    public string Syllabus { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation property
    public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
}