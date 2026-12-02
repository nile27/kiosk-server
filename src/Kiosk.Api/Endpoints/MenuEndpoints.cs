using Kiosk.Api.Data;
using Kiosk.Shared.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Kiosk.Api.Endpoints;

public static class MenuEndpoints
{
    public static void MapMenuEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api").WithTags("Menu");

        group.MapGet("/categories", async (AppDbContext db) =>
            await db.Categories
                .OrderBy(c => c.SortOrder)
                .Select(c => new CategoryDto(c.Id, c.Name))
                .ToListAsync())
            .WithName("GetCategories");

        group.MapGet("/menus", async (AppDbContext db) =>
            await db.Menus
                .OrderBy(m => m.CategoryId)
                .ThenBy(m => m.SortOrder)
                .Select(m => new MenuDto(m.Id, m.CategoryId, m.Name, m.Price, m.ImageUrl, m.IsSoldOut))
                .ToListAsync())
            .WithName("GetMenus");
    }
}
