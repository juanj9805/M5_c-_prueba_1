using System.ComponentModel.DataAnnotations;

namespace test.Models;

public class Booking
{
    public int Id { get; set; }
    
    public int SportSpaceId { get; set; }
    public SportSpace? SportSpace  { get; set; }
    
    public int UserId { get; set; }
    public User? User  { get; set; }
    
    [Required]
    public DateTime DateStart { get; set; }
    [Required]
    public DateTime DateEnd { get; set; }
    
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdateAt { get; set; } = DateTime.UtcNow;
}