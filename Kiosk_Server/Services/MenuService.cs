using Kiosk_Server.Data;
using Kiosk_Server.Dtos;
using Kiosk_Server.Entities;
using Microsoft.EntityFrameworkCore;

namespace Kiosk_Server.Services;

public class MenuService : IMenuService
{
    private readonly AppDbContext _db;
    public MenuService(AppDbContext db)
    {
        _db = db;
    }


    // 카테고리 목록 조회 함수 (Id 순)
    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        return await _db.Categories
            .OrderBy(c => c.Id)
            .Select(c => new CategoryDto(c.Id, c.Name))
            .ToListAsync();
    }

    // 카테고리 추가 함수 (같은 이름이면 409)
    public async Task<ServiceResult<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request)
    {
        var name = request.Name.Trim();
        if (await _db.Categories.AnyAsync(c => c.Name == name))
        {
            return ServiceResult<CategoryDto>.Fail(ServiceErrorType.Conflict, "이미 있는 카테고리 이름이에요");
        }

        var category = new Category { Name = name };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return ServiceResult<CategoryDto>.Ok(new CategoryDto(category.Id, category.Name));
    }

    // 카테고리 이름 수정 함수 (없으면 404, 같은 이름이 다른 곳에 있으면 409)
    public async Task<ServiceResult<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryRequest request)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null)
        {
            return ServiceResult<CategoryDto>.Fail(ServiceErrorType.NotFound, "카테고리를 찾을 수 없어요");
        }

        var name = request.Name.Trim();
        if (await _db.Categories.AnyAsync(c => c.Name == name && c.Id != id))
        {
            return ServiceResult<CategoryDto>.Fail(ServiceErrorType.Conflict, "이미 있는 카테고리 이름이에요");
        }

        category.Name = name;
        await _db.SaveChangesAsync();

        return ServiceResult<CategoryDto>.Ok(new CategoryDto(category.Id, category.Name));
    }

    // 카테고리 삭제 함수 (없으면 404, 메뉴가 들어 있으면 409)
    public async Task<ServiceResult<CategoryDto>> DeleteCategoryAsync(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null)
        {
            return ServiceResult<CategoryDto>.Fail(ServiceErrorType.NotFound, "카테고리를 찾을 수 없어요");
        }

        if (await _db.Menus.AnyAsync(m => m.CategoryId == id))
        {
            return ServiceResult<CategoryDto>.Fail(ServiceErrorType.Conflict, "메뉴가 있는 카테고리는 삭제할 수 없어요. 메뉴를 먼저 옮기거나 삭제해 주세요");
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        return ServiceResult<CategoryDto>.Ok(new CategoryDto(category.Id, category.Name));
    }
}


