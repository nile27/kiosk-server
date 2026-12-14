using Kiosk_Server.Dtos;
using Kiosk_Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kiosk_Server.Controllers;

[ApiController]
[Route("api/menus")]
public class MenusController : ApiControllerBase
{
    private readonly IMenuService _menuService;

    public MenusController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    // 메뉴 목록 조회 함수 (GET api/menus)
    [HttpGet]
    public async Task<ActionResult<List<MenuDto>>> GetAll()
    {
        return await _menuService.GetMenusAsync();
    }

    // 메뉴 추가 함수 (POST api/menus)
    [HttpPost]
    public async Task<ActionResult<MenuDto>> Create(CreateMenuRequest request)
    {
        var result = await _menuService.CreateMenuAsync(request);
        if (!result.IsSuccess)
        {
            return ToProblem(result);
        }

        return Created($"/api/menus/{result.Value!.Id}", result.Value);
    }

    // 메뉴 정보 수정 함수 (PUT api/menus/{id})
    [HttpPut("{id:int}")]
    public async Task<ActionResult<MenuDto>> Update(int id, UpdateMenuRequest request)
    {
        var result = await _menuService.UpdateMenuAsync(id, request);
        if (!result.IsSuccess)
        {
            return ToProblem(result);
        }

        return result.Value!;
    }

    // 메뉴 삭제 함수 (DELETE api/menus/{id})
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _menuService.DeleteMenuAsync(id);
        if (!result.IsSuccess)
        {
            return ToProblem(result);
        }

        return NoContent();
    }

    // 품절 변경 함수 (PATCH api/menus/{id}/sold-out)
    [HttpPatch("{id:int}/sold-out")]
    public async Task<ActionResult<MenuDto>> UpdateSoldOut(int id, UpdateSoldOutRequest request)
    {
        var result = await _menuService.UpdateSoldOutAsync(id, request);
        if (!result.IsSuccess)
        {
            return ToProblem(result);
        }

        return result.Value!;
    }
}