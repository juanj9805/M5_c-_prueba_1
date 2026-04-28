using System.ComponentModel.DataAnnotations;

namespace test.Models;

public enum TypeSport {Soccer, Basketball, Swiming}

public class SportSpace
{
    public int Id { get; set; }
    
    [Required, MaxLength(45)]
    public string Name { get; set; } = string.Empty;
    
    [Required]
    public TypeSport TypeSport { get; set; }    
    
    [Required]
    public int Capacity { get; set; }
    
    [Required]
    public string Img { get; set; }
    
    public List<Booking>? Bookings { get; set; }
    
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdateAt { get; set; } = DateTime.UtcNow;
}