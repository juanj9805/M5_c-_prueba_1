using Microsoft.EntityFrameworkCore;
using test.Data;
using test.Interfaces;
using test.Models;

namespace test.Services;

public class BookingService : ICruService<Booking>
{
    private readonly MysqlDbContext _context;

    public BookingService(MysqlDbContext context)
    {
        _context = context;
    }
    
    public Booking Create(Booking entity)
    {
        if (entity.DateStart < DateTime.Now)
            throw new InvalidOperationException("It is not possible booking on the past");
        
        if (entity.DateStart > entity.DateEnd)
            throw new InvalidOperationException("Date start must be minor than Date end");
        
        try
        {
            _context.bookings.Add(entity);
            _context.SaveChanges();
            return entity;
        }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Could not save booking.", ex);
        }
    }

    public async Task<IEnumerable<Booking>> GetAllAsync()
    {
        try
        {
            return await _context.bookings.ToListAsync();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not retrieve bookings.", ex);
        }
    }

    public async Task<Booking> GetByIdAsync(int id)
    {
        try
        {
            var bookings = await _context.bookings.FindAsync(id)
                         ?? throw new KeyNotFoundException($"bookings with id {id} not found.");
            return bookings;
        }
        catch (KeyNotFoundException) { throw; }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Could not retrieve booking.", ex);
        }
    }

    public async Task<Booking> UpdateAsync(Booking entity)
    {
        try
        {
            var existing = await _context.bookings.FindAsync(entity.Id)
                           ?? throw new KeyNotFoundException($"Booking with id {entity.Id} not found.");

            existing.UserId = entity.UserId;
            existing.SportSpaceId = entity.SportSpaceId;
            existing.DateStart = entity.DateStart;
            existing.DateEnd = entity.DateEnd;
            existing.UpdateAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }
        catch (KeyNotFoundException) { throw; }
        catch (DbUpdateException ex)
        {
            throw new InvalidOperationException("Could not update booking.", ex);
        }
    }
}