using Microsoft.EntityFrameworkCore;
using test.Data;
using test.Interfaces;
using test.Models;

namespace test.Services;

public class SportSpaceService : ICruService<SportSpace>
{
    private readonly MysqlDbContext _context;

    public SportSpaceService(MysqlDbContext context)
    {
        _context = context;
    }
    
    public SportSpace Create(SportSpace entity)
    {
        try
        {
            _context.sportSpaces.Add(entity);
            _context.SaveChanges();
            return entity;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Could not save space.", ex);
        }
    }

    public async Task<IEnumerable<SportSpace>> GetAllAsync()
    {
        try
        {
            return await _context.sportSpaces.ToListAsync();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not retrieve spaces.", ex);
        }
    }

    public async Task<SportSpace> GetByIdAsync(int id)
    {
        try
        {
            var spaces = await _context.sportSpaces.FindAsync(id)
                       ?? throw new KeyNotFoundException($"space with id {id} not found.");
            return spaces;
        }
        catch (KeyNotFoundException) { throw; }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not retrieve space.", ex);
        }
    }

    public async Task<SportSpace> UpdateAsync(SportSpace entity)
    {
        try
        {
            var existing = await _context.sportSpaces.FindAsync(entity.Id)
                           ?? throw new KeyNotFoundException($"SportSpace with id {entity.Id} not found.");

            existing.Name = entity.Name;
            existing.TypeSport = entity.TypeSport;
            existing.Capacity = entity.Capacity;
            existing.Img= entity.Img;
            existing.UpdateAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }
        catch (KeyNotFoundException) { throw; }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Could not update space.", ex);
        }
    }
}