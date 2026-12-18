using Microsoft.EntityFrameworkCore;

namespace Guitar_Maui.Model.Services;

public interface IEntity
{
    int Id { get; }
}

public abstract class BaseServiceClass<TModel>(IDbContextFactory<dbContext> _context) where TModel : class, IEntity
 {
     public async Task<List<TModel>> GetAllAsync()
     {
         await using var context = await _context.CreateDbContextAsync();
         return await context.Set<TModel>().ToListAsync();
     }

     public async Task<TModel?> GetAsync(int id)
     {
         await using var context = await _context.CreateDbContextAsync();
         return await context.FindAsync<TModel>(id);
     }
     protected async Task<TModel?> GetAsync(int id, dbContext context)
     {
         return await context.FindAsync<TModel>(id);
     }

     public async Task<TModel?> GetAsync(TModel tm)
     {
         await using var context = await _context.CreateDbContextAsync();
         return await context.FindAsync<TModel>(tm.Id);
     }

     public async Task AddAsync(TModel tm)
     {
         await using var context = await _context.CreateDbContextAsync();
         await context.AddAsync(tm);
         await context.SaveChangesAsync();
     }

     public async Task DeleteAsync(TModel tm)
     {
         await using var context = await _context.CreateDbContextAsync();
         context.Set<TModel>().Remove(tm);
     }

     public async Task DeleteAsync(int id)
     {
         await using var context = await _context.CreateDbContextAsync();
         await  context.Set<TModel>()
             .Where(x => x.Id == id)
             .ExecuteDeleteAsync<TModel>();
     }

     public async Task UpdateAsync(TModel New)
     {
         await using var context = await _context.CreateDbContextAsync();
         var old = await GetAsync(New) ?? throw new KeyNotFoundException($"{typeof(TModel).Name} with id {New.Id} not found.");
         context.Entry(old).CurrentValues.SetValues(New);
         await context.SaveChangesAsync();
     }
 }