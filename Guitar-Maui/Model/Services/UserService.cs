using Guitar_Maui.Model.Tables;
using Microsoft.EntityFrameworkCore;

namespace Guitar_Maui.Model.Services;

public class UserService(IDbContextFactory<dbContext> _context) : BaseServiceClass<User>(_context)
{
    
}