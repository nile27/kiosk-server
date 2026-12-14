using Kiosk_Server.Dtos;
using Kiosk_Server.Services;
using Microsoft.AspNetCore.Mvc;


namespace Kiosk_Server.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{

    private readonly IMenuService _menuService;

    public CategoriesController(IMenuService menuService)
    {
        _menuService = menuService;
    }

    // 카테고리 목록 조회 함수 (GET api/categories)
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll()
    {
        return await _menuService.GetCategoriesAsync();
    }

    // 카테고리 추가 함수 (POST api/categories)
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(CreateCategoryRequest request)
    {
        var result = await _menuService.CreateCategoryAsync(request);
        if (!result.IsSuccess)
        {
            return ToProblem(result);
        }

        return Created($"/api/categories/{result.Value!.Id}", result.Value);
    }

    // 카테고리 이름 수정 함수 (PUT api/categories/{id})
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoryDto>> Update(int id, UpdateCategoryRequest request)
    {
        var result = await _menuService.UpdateCategoryAsync(id, request);
        if (!result.IsSuccess)
        {
            return ToProblem(result);
        }

        return result.Value!;
    }

    // 카테고리 삭제 함수 (DELETE api/categories/{id})
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _menuService.DeleteCategoryAsync(id);
        if (!result.IsSuccess)
        {
            return ToProblem(result);
        }

        return NoContent();
    }

    // 실패 결과를 404/409 응답으로 바꾸는 함수
    private ObjectResult ToProblem<T>(ServiceResult<T> result)
    {
        var statusCode = result.Error == ServiceErrorType.NotFound
            ? StatusCodes.Status404NotFound
            : StatusCodes.Status409Conflict;

        return Problem(detail: result.Message, statusCode: statusCode);
    }
}
