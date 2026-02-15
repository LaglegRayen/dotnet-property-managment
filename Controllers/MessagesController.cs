using Microsoft.AspNetCore.Mvc;
using RealEstateAdmin.Models;
using RealEstateAdmin.Services;
using Microsoft.AspNetCore.Authorization;

namespace RealEstateAdmin.Controllers
{
    [Authorize]
    public class MessagesController : Controller
    {
        private readonly IMessageService _messageService;

        public MessagesController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        // GET: Messages
        public async Task<IActionResult> Index()
        {
            var messages = await _messageService.GetAllMessagesAsync();
            return View(messages);
        }

        // GET: Messages/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var message = await _messageService.GetMessageByIdAsync(id);
            if (message == null)
            {
                return NotFound();
            }

            // Mark as read
            if (message.Status == MessageStatus.Unread)
            {
                await _messageService.MarkAsReadAsync(id);
            }

            return View(message);
        }

        // POST: Messages/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, MessageStatus status)
        {
            var message = await _messageService.GetMessageByIdAsync(id);
            if (message == null)
            {
                return NotFound();
            }

            message.Status = status;
            await _messageService.UpdateMessageAsync(message);
            TempData["Success"] = "Statut du message mis à jour!";
            return RedirectToAction(nameof(Index));
        }

        // GET: Messages/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var message = await _messageService.GetMessageByIdAsync(id);
            if (message == null)
            {
                return NotFound();
            }
            return View(message);
        }

        // POST: Messages/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _messageService.DeleteMessageAsync(id);
            TempData["Success"] = "Message supprimé avec succès!";
            return RedirectToAction(nameof(Index));
        }
    }
}
