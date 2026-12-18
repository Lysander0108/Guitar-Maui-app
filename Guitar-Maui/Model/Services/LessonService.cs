using Microsoft.EntityFrameworkCore;
using Guitar_Maui.Model.Tables;

namespace Guitar_Maui.Model.Services;

public class LessonService(IDbContextFactory<dbContext> _context) : BaseServiceClass<Lesson>(_context)
{
    public async Task CreateLesson(int day, string name, string description, bool isCompleted, Course course,Lesson.Status status)
    {
        await using var context = await _context.CreateDbContextAsync();
        var lesson = new Lesson()
        {
            Id = course.Id,
            Day = day,
            Name = name,
            Description = description,
            IsCompleted = isCompleted,
            Course = course,
            LessonStatus = status
        };
    }

    public async Task CreateLesson(Lesson lesson)
    {
        await using var context = await _context.CreateDbContextAsync();
        var New = lesson;
        await context.AddAsync(New);
        await context.SaveChangesAsync();


    }
}

