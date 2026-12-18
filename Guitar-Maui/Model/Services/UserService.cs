using Guitar_Maui.Model.Tables;
using Microsoft.EntityFrameworkCore;

namespace Guitar_Maui.Model.Services;

public class UserService(IDbContextFactory<dbContext> _context) : BaseServiceClass<User>(_context)
{
    public async Task IncreaseStreakAsync(User user)
    {
        await using var context = await _context.CreateDbContextAsync();
        var old = await GetAsync(user.Id,context);
        
        if (old is null)
            throw new InvalidOperationException($"user is null (not found)");
        
        old.CurrentStreak++;
        await context.SaveChangesAsync();
    }
}