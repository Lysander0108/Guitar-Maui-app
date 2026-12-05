using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Guitar_Maui.Model.Services;

namespace Guitar_Maui.Model.Tables;

public class User : IEntity
{
    [Key] 
    public int Id { get; set; }
    
    [Required]
    [MaxLength(15)] 
    [MinLength(3)]
    public required string UserName { get; set; }
    
    public int CurrentStreak { get; set; } = 0;

    public List<Lesson> Lessons { get; set; } = [];
    public List<Course> Courses { get; set; } = [];





}