using Microsoft.EntityFrameworkCore;

namespace Guitar_Maui.Model.Services;

public interface IEntity
{
    int Id { get; }
}

public abstract class BaseServiceClass<TModel>(IDbContextFactory<dbContext> _context) where TModel : class, IEntity
 {
     public async Task<List<TModel>> GetAll()
     {
         await using var context = await _context.CreateDbContextAsync();
         return await context.Set<TModel>().ToListAsync();
     }

     public async Task AddAsync(TModel tm)
     {
         await using var context = await _context.CreateDbContextAsync();
         await context.AddAsync(tm);
         await context.SaveChangesAsync();
     }

     public async Task Delete(TModel tm)
     {
         await using var context = await _context.CreateDbContextAsync();
         context.Set<TModel>().Remove(tm);
         await context.SaveChangesAsync();
     }

     public async Task Delete(int id)
     {
         await using var context = await _context.CreateDbContextAsync();
         await  context.Set<TModel>()
             .Where(x => x.Id == id)
             .ExecuteDeleteAsync<TModel>();
     }
    
 }