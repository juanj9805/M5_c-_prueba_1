using Microsoft.EntityFrameworkCore;
using test.Data;
using test.Interfaces;
using test.Models;

namespace test.Services;

public class UserService : ICruService<User>
{
    private readonly MysqlDbContext _context;

    public UserService(MysqlDbContext context)
    {
        _context = context;
    }
    
    public User Create(User entity)
    {
        
        try
        {
            _context.users.Add(entity);
            _context.SaveChanges();
            return entity;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Could not save user.", ex);
        }
    }

    public async Task<IEnumerable<User>> GetAllAsync()
    {
        try
        {
            return await _context.users.ToListAsync();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not retrieve users.", ex);
        }
    }

    public async Task<User> GetByIdAsync(int id)
    {
        try
        {
            var user = await _context.users.FindAsync(id)
                        ?? throw new KeyNotFoundException($"Owner with id {id} not found.");
            return user;
        }
        catch (KeyNotFoundException) { throw; }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not retrieve user.", ex);
        }
    }

    public async Task<User> UpdateAsync(User entity)
    {
        try
        {
            var existing = await _context.users.FindAsync(entity.Id)
                           ?? throw new KeyNotFoundException($"User with id {entity.Id} not found.");

            existing.Name = entity.Name;
            existing.Document = entity.Document;
            existing.Email = entity.Email;
            existing.Phone = entity.Phone;
            existing.UpdateAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }
        catch (KeyNotFoundException) { throw; }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Could not update user.", ex);
        }
    }
}