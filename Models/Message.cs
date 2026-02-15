using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RealEstateAdmin.Models;

public enum MessageStatus
{
    Unread,
    Read,
    Replied
}

public class Message
{
    public int Id { get; set; }
    
    [Required]
    [StringLength(100)]
    public string SenderName { get; set; } = string.Empty;
    
    [Required]
    [EmailAddress]
    public string SenderEmail { get; set; } = string.Empty;
    
    [Phone]
    public string? SenderPhone { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Subject { get; set; } = string.Empty;
    
    [Required]
    public string Content { get; set; } = string.Empty;
    
    public int? PropertyId { get; set; }
    
    [ForeignKey("PropertyId")]
    public Property? Property { get; set; }
    
    public MessageStatus Status { get; set; } = MessageStatus.Unread;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime? ReadAt { get; set; }
}