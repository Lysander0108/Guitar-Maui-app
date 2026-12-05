using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Guitar_Maui.Model.Services;

namespace Guitar_Maui.Model.Tables;

public class Lesson: IEntity
{
    [Key]
    public int Id { get; set; }
    
    [MaxLength(20)]
    public required string Name { get; set; }

    [MaxLength(200)]
    public string SomeInfo { get; set; } = "";

    public bool IsCompleted { get; set; } = false;
    
    public int CourseId { get; set; }
    public Course? Course { get; set; }
}