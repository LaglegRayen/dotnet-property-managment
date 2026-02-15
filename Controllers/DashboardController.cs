using Microsoft.AspNetCore.Mvc;
using RealEstateAdmin.Services;
using Microsoft.AspNetCore.Authorization;

namespace RealEstateAdmin.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IStatisticsService _statisticsService;
        private readonly IPropertyService _propertyService;
        private readonly IMessageService _messageService;

        public DashboardController(
            IStatisticsService statisticsService,
            IPropertyService propertyService,
            IMessageService messageService)
        {
            _statisticsService = statisticsService;
            _propertyService = propertyService;
            _messageService = messageService;
        }

        public async Task<IActionResult> Index()
        {
            var statistics = await _statisticsService.GetDashboardStatisticsAsync();
            var recentProperties = (await _propertyService.GetAllPropertiesAsync()).Take(5);
            var unreadMessages = await _messageService.GetUnreadMessagesAsync();

            ViewBag.RecentProperties = recentProperties;
            ViewBag.UnreadMessages = unreadMessages.Take(5);

            return View(statistics);
        }
    }
}
