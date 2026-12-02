using Kiosk.Api.Data;
using Kiosk.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Kiosk.Api.Services;

public class MenuService : IMenuService
{
    private readonly AppDbContext _db;

    public MenuService(AppDbContext db)
    {
        _db = db;
    }

    public Task<List<CategoryDto>> GetCategoriesAsync() =>
        _db.Categories
            .OrderBy(c => c.SortOrder)
            .Select(c => new CategoryDto(c.Id, c.Name))
            .ToListAsync();

    public Task<List<MenuDto>> GetMenusAsync() =>
        _db.Menus
            .OrderBy(m => m.CategoryId)
            .ThenBy(m => m.SortOrder)
            .Select(m => new MenuDto(m.Id, m.CategoryId, m.Name, m.Price, m.ImageUrl, m.IsSoldOut))
            .ToListAsync();
}
