using Microsoft.EntityFrameworkCore;
using RealEstateAdmin.Data;
using RealEstateAdmin.Models;

namespace RealEstateAdmin.Services;

public class MessageService : IMessageService
{
    private readonly ApplicationDbContext _context;

    public MessageService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Message>> GetAllMessagesAsync()
    {
        return await _context.Messages
            .Include(m => m.Property)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task<Message?> GetMessageByIdAsync(int id)
    {
        return await _context.Messages
            .Include(m => m.Property)
            .FirstOrDefaultAsync(m => m.Id == id);
    }

    public async Task<Message> CreateMessageAsync(Message message)
    {
        message.CreatedAt = DateTime.UtcNow;
        _context.Messages.Add(message);
        await _context.SaveChangesAsync();
        return message;
    }

    public async Task<bool> UpdateMessageAsync(Message message)
    {
        _context.Entry(message).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await MessageExistsAsync(message.Id))
                return false;
            throw;
        }
    }

    public async Task<bool> DeleteMessageAsync(int id)
    {
        var message = await _context.Messages.FindAsync(id);
        if (message == null)
            return false;

        _context.Messages.Remove(message);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MessageExistsAsync(int id)
    {
        return await _context.Messages.AnyAsync(e => e.Id == id);
    }

    public async Task<int> GetUnreadCountAsync()
    {
        return await _context.Messages.CountAsync(m => m.Status == MessageStatus.Unread);
    }

    public async Task<IEnumerable<Message>> GetRecentMessagesAsync(int count)
    {
        return await _context.Messages
            .Include(m => m.Property)
            .OrderByDescending(m => m.CreatedAt)
            .Take(count)
            .ToListAsync();
    }

    public async Task<IEnumerable<Message>> GetUnreadMessagesAsync()
    {
        return await _context.Messages
            .Include(m => m.Property)
            .Where(m => m.Status == MessageStatus.Unread)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();
    }

    public async Task<bool> MarkAsReadAsync(int id)
    {
        var message = await _context.Messages.FindAsync(id);
        if (message == null)
            return false;

        message.Status = MessageStatus.Read;
        message.ReadAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }
}