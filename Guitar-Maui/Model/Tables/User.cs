using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Guitar_Maui.Model.Services;

namespace Guitar_Maui.Model.Tables;

[Index(nameof(PublicId), IsUnique = true)]
public class User : IEntity
{
    [Key] 
    public int Id { get; set; }
    public Guid PublicId { get; set; } = Guid.NewGuid();
    
    [Required]
    [MaxLength(15)] 
    [MinLength(3)]
    public required string UserName { get; set; }
    
    public int CurrentStreak { get; set; } = 0;
    
    public List<Course> Courses { get; set; } = [];
}
