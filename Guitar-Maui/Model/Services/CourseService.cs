using Guitar_Maui.Model.Tables;
using Microsoft.EntityFrameworkCore;
namespace Guitar_Maui.Model.Services;

public class CourseService(IDbContextFactory<dbContext> _context) : BaseServiceClass<Course>(_context)
{
    public async Task CreateNewCourseAsync(User user)
    {
        await using var context = await _context.CreateDbContextAsync();
        var course = new Course
        {
            UserId = user.Id,
            User = user,
            
        };
        await context.Courses.AddAsync(course);
        await context.SaveChangesAsync();
    } 
    public async Task CreateNewCourseAsync(User user, List<Lesson> lessons)
    {
        await using var context = await _context.CreateDbContextAsync();
        var course = new Course
        {
            UserId = user.Id,
            User = user,
            Lessons = lessons
            
        };
        await context.Courses.AddAsync(course);
        await context.SaveChangesAsync();
    } 
    
}