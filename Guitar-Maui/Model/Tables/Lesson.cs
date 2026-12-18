using System.ComponentModel.DataAnnotations;
using Guitar_Maui.Model.Services;

namespace Guitar_Maui.Model.Tables;

public class Lesson: IEntity
{
    

    [Key]
    public int Id { get; set; }
    
    public required int Day { get; set; }
    
    [MaxLength(20)]
    public required string Name { get; set; }

    [MaxLength(200)]
    public string Description { get; set; } = "";

    public bool IsCompleted { get; set; } = false;

  public Status LessonStatus { get; set; }
    public int CourseId { get; set; }
    public required Course Course { get; set; }
    public enum Status
    {
        Past = -1,
        Today = 0,
        Future = 1
    }
}