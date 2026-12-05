using Microsoft.EntityFrameworkCore;
using Guitar_Maui.Model.Tables;

namespace Guitar_Maui.Model.Services;

public class LessonService(IDbContextFactory<dbContext> _context) : BaseServiceClass<Lesson>(_context)
{
    
    
}