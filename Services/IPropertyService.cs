using RealEstateAdmin.Models;

namespace RealEstateAdmin.Services;

public interface IPropertyService
{
    Task<IEnumerable<Property>> GetAllPropertiesAsync();
    Task<Property?> GetPropertyByIdAsync(int id);
    Task<Property> CreatePropertyAsync(Property property);
    Task<bool> UpdatePropertyAsync(Property property);
    Task<bool> DeletePropertyAsync(int id);
    Task<bool> PropertyExistsAsync(int id);
    Task<IEnumerable<Property>> GetRecentPropertiesAsync(int count);
}