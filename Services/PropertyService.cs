using Microsoft.EntityFrameworkCore;
using RealEstateAdmin.Data;
using RealEstateAdmin.Models;

namespace RealEstateAdmin.Services;

public class PropertyService : IPropertyService
{
    private readonly ApplicationDbContext _context;

    public PropertyService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Property>> GetAllPropertiesAsync()
    {
        return await _context.Properties
            .Include(p => p.Owner)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Property?> GetPropertyByIdAsync(int id)
    {
        return await _context.Properties
            .Include(p => p.Owner)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Property> CreatePropertyAsync(Property property)
    {
        property.CreatedAt = DateTime.UtcNow;
        _context.Properties.Add(property);
        await _context.SaveChangesAsync();
        return property;
    }

    public async Task<bool> UpdatePropertyAsync(Property property)
    {
        property.UpdatedAt = DateTime.UtcNow;
        _context.Entry(property).State = EntityState.Modified;
        try
        {
            await _context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await PropertyExistsAsync(property.Id))
                return false;
            throw;
        }
    }

    public async Task<bool> DeletePropertyAsync(int id)
    {
        var property = await _context.Properties.FindAsync(id);
        if (property == null)
            return false;

        _context.Properties.Remove(property);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> PropertyExistsAsync(int id)
    {
        return await _context.Properties.AnyAsync(e => e.Id == id);
    }

    public async Task<IEnumerable<Property>> GetRecentPropertiesAsync(int count)
    {
        return await _context.Properties
            .Include(p => p.Owner)
            .OrderByDescending(p => p.CreatedAt)
            .Take(count)
            .ToListAsync();
    }
}