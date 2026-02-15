using Microsoft.EntityFrameworkCore;
using RealEstateAdmin.Data;

namespace RealEstateAdmin.Services;

public class StatisticsService : IStatisticsService
{
    private readonly ApplicationDbContext _context;

    public StatisticsService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatistics> GetDashboardStatisticsAsync()
    {
        var totalProperties = await _context.Properties.CountAsync();
        var totalUsers = await _context.Users.CountAsync();
        var unreadMessages = await _context.Messages.CountAsync(m => m.Status == Models.MessageStatus.Unread);
        var activeListings = await _context.Properties.CountAsync(p => p.Status == "Available");
        var totalRevenue = await _context.Properties.Where(p => p.Status == "Sold").SumAsync(p => p.Price);

        return new DashboardStatistics
        {
            TotalProperties = totalProperties,
            TotalUsers = totalUsers,
            UnreadMessages = unreadMessages,
            ActiveListings = activeListings,
            TotalRevenue = totalRevenue
        };
    }
}
