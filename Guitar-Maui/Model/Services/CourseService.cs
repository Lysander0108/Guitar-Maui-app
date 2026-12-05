using Guitar_Maui.Model.Tables;
using Microsoft.EntityFrameworkCore;
namespace Guitar_Maui.Model.Services;

public class CourseService(IDbContextFactory<dbContext> _context) : BaseServiceClass<Course>(_context)
{
    
}