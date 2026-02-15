using System.ComponentModel.DataAnnotations;

namespace RealEstateAdmin.Models;

public class PropertyRequest
{
    public int Id { get; set; }
    
    public int PropertyId { get; set; }
    
    public int UserId { get; set; }
    
    public string RequestType { get; set; } = "Viewing";
    
    public string? Message { get; set; }
    
    public string Status { get; set; } = "Pending";
    
    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? ScheduledDate { get; set; }
}