using Microsoft.EntityFrameworkCore;
using Guitar_Maui.Model.Tables;

namespace Guitar_Maui.Model;

public class dbContext : DbContext
{
    public dbContext(DbContextOptions<dbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<Course> Courses => Set<Course>();

}