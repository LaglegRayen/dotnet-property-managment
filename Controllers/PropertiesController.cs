using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RealEstateAdmin.Models;
using RealEstateAdmin.Services;
using Microsoft.AspNetCore.Authorization;

namespace RealEstateAdmin.Controllers
{
    [Authorize]
    public class PropertiesController : Controller
    {
        private readonly IPropertyService _propertyService;
        private readonly IUserService _userService;

        public PropertiesController(IPropertyService propertyService, IUserService userService)
        {
            _propertyService = propertyService;
            _userService = userService;
        }

        // GET: Properties
        public async Task<IActionResult> Index()
        {
            var properties = await _propertyService.GetAllPropertiesAsync();
            return View(properties);
        }

        // GET: Properties/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null)
            {
                return NotFound();
            }
            return View(property);
        }

        // GET: Properties/Create
        public async Task<IActionResult> Create()
        {
            await PopulateOwnersDropdown();
            return View();
        }

        // POST: Properties/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Property property)
        {
            if (ModelState.IsValid)
            {
                await _propertyService.CreatePropertyAsync(property);
                TempData["Success"] = "Bien immobilier créé avec succès!";
                return RedirectToAction(nameof(Index));
            }
            await PopulateOwnersDropdown(property.OwnerId);
            return View(property);
        }

        // GET: Properties/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null)
            {
                return NotFound();
            }
            await PopulateOwnersDropdown(property.OwnerId);
            return View(property);
        }

        // POST: Properties/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Property property)
        {
            if (id != property.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _propertyService.UpdatePropertyAsync(property);
                TempData["Success"] = "Bien immobilier modifié avec succès!";
                return RedirectToAction(nameof(Index));
            }
            await PopulateOwnersDropdown(property.OwnerId);
            return View(property);
        }

        // GET: Properties/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var property = await _propertyService.GetPropertyByIdAsync(id);
            if (property == null)
            {
                return NotFound();
            }
            return View(property);
        }

        // POST: Properties/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _propertyService.DeletePropertyAsync(id);
            TempData["Success"] = "Bien immobilier supprimé avec succès!";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateOwnersDropdown(int? selectedOwnerId = null)
        {
            var agents = await _userService.GetUsersByRoleAsync("Agent");
            ViewBag.Owners = new SelectList(agents, "Id", "Name", selectedOwnerId);
        }
    }
}
