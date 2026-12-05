using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Guitar_Maui.Model.Services;


namespace Guitar_Maui.Model.Tables;

public class Course: IEntity
{
    [Key]
    public int Id { get; set; }
    
    public List<Lesson> Lessons { get; set; } = [];
    
    [Required]
    public required int UserId { get; set; }
    [Required]
    public required User User { get; set; }
    
    [NotMapped]
    public double CompletionPercentage =>
        Lessons.Count == 0
            ? 0
            : (double)Lessons.Count(l => l.IsCompleted) / Lessons.Count * 100;


}