using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Guitar_Maui.Model.Services;

namespace Guitar_Maui.Model.Tables;

public class Lesson: IEntity
{
    [Key]
    public int Id { get; set; }

    [MaxLength(40)]
    public string SomeInfo { get; set; } = "";
}