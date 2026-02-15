using RealEstateAdmin.Models;

namespace RealEstateAdmin.Services;

public interface IMessageService
{
    Task<IEnumerable<Message>> GetAllMessagesAsync();
    Task<Message?> GetMessageByIdAsync(int id);
    Task<Message> CreateMessageAsync(Message message);
    Task<bool> UpdateMessageAsync(Message message);
    Task<bool> DeleteMessageAsync(int id);
    Task<bool> MessageExistsAsync(int id);
    Task<int> GetUnreadCountAsync();
    Task<IEnumerable<Message>> GetRecentMessagesAsync(int count);
    Task<IEnumerable<Message>> GetUnreadMessagesAsync();
    Task<bool> MarkAsReadAsync(int id);
}