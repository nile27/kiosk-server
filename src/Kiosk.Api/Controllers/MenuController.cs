using Kiosk.Api.Services;
using Kiosk.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Kiosk.Api.Controllers;

[ApiController]
[Route("api")]
public class MenuController : ControllerBase
{
    private readonly IMenuService _menuService;

    public MenuController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<CategoryDto>>> GetCategories()
    {
        return await _menuService.GetCategoriesAsync();
    }

    [HttpGet("menus")]
    public async Task<ActionResult<List<MenuDto>>> GetMenus()
    {
        return await _menuService.GetMenusAsync();
    }
}
