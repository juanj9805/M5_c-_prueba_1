using System.ComponentModel.DataAnnotations;

namespace test.Models;

public class User
{
    public int Id { get; set; }
    
    [Required, MaxLength(45)]
    public string Name { get; set; } = string.Empty;
    
    [Required, MaxLength(45)]
    public string Document { get; set; } = string.Empty;
    
    [EmailAddress, Required, MaxLength(45)]
    public string Email{ get; set; } = string.Empty;
    
    [Phone, MaxLength(11)]
    public string Phone { get; set; } = string.Empty;
    
    public List<Booking>? Bookings { get; set; }
    
    public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdateAt { get; set; } = DateTime.UtcNow;
}