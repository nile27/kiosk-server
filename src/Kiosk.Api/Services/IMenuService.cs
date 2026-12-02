using Kiosk.Api.Dtos;

namespace Kiosk.Api.Services;

public interface IMenuService
{
    Task<List<CategoryDto>> GetCategoriesAsync();
    Task<List<MenuDto>> GetMenusAsync();
}
