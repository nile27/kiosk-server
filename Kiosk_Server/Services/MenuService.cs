using Kiosk_Server.Data;
using Kiosk_Server.Dtos;
using Kiosk_Server.Entities;
using Kiosk_Server.Mappings;
using Microsoft.EntityFrameworkCore;

namespace Kiosk_Server.Services;

public class MenuService : IMenuService
{
    private readonly AppDbContext _db;


    public MenuService(AppDbContext db)
    {
        _db = db;
    }

    // 카테고리 목록 조회 함수 
    public async Task<List<CategoryDto>> GetCategoriesAsync()
    {
        return await _db.Categories
            .OrderBy(c => c.Id)
            .Select(c => new CategoryDto(c.Id, c.Name))
            .ToListAsync();
    }

    // 카테고리 추가 함수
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

        return ServiceResult<CategoryDto>.Ok(category.ToDto());
    }

    // 카테고리 이름 수정 함수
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

        return ServiceResult<CategoryDto>.Ok(category.ToDto());
    }

    // 카테고리 삭제 함수 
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

        return ServiceResult<CategoryDto>.Ok(category.ToDto());
    }

    // 메뉴 목록 조회 함수
    public async Task<List<MenuDto>> GetMenusAsync()
    {
        var menus = await _db.Menus
            .OrderBy(m => m.CategoryId)
            .ThenBy(m => m.Id)
            .ToListAsync();

        return menus.Select(m => m.ToDto()).ToList();
    }

    // 메뉴 추가 함수
    public async Task<ServiceResult<MenuDto>> CreateMenuAsync(CreateMenuRequest request)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == request.CategoryId))
        {
            return ServiceResult<MenuDto>.Fail(ServiceErrorType.BadRequest, "없는 카테고리예요");
        }

        var name = request.Name.Trim();
        if (await _db.Menus.AnyAsync(m => m.Name == name))
        {
            return ServiceResult<MenuDto>.Fail(ServiceErrorType.Conflict, "이미 있는 메뉴 이름이에요");
        }

        var menu = new Menu
        {
            CategoryId = request.CategoryId,
            Name = name,
            Price = request.Price,
            ImageUrl = request.ImageUrl,
            IsSoldOut = false,
        };
        _db.Menus.Add(menu);
        await _db.SaveChangesAsync();

        return ServiceResult<MenuDto>.Ok(menu.ToDto());
    }

    // 메뉴 정보 수정 함수 
    public async Task<ServiceResult<MenuDto>> UpdateMenuAsync(int id, UpdateMenuRequest request)
    {
        var menu = await _db.Menus.FindAsync(id);
        if (menu is null)
        {
            return ServiceResult<MenuDto>.Fail(ServiceErrorType.NotFound, "메뉴를 찾을 수 없어요");
        }

        if (!await _db.Categories.AnyAsync(c => c.Id == request.CategoryId))
        {
            return ServiceResult<MenuDto>.Fail(ServiceErrorType.BadRequest, "없는 카테고리예요");
        }

        var name = request.Name.Trim();
        if (await _db.Menus.AnyAsync(m => m.Name == name && m.Id != id))
        {
            return ServiceResult<MenuDto>.Fail(ServiceErrorType.Conflict, "이미 있는 메뉴 이름이에요");
        }

        menu.CategoryId = request.CategoryId;
        menu.Name = name;
        menu.Price = request.Price;
        menu.ImageUrl = request.ImageUrl;
        await _db.SaveChangesAsync();

        return ServiceResult<MenuDto>.Ok(menu.ToDto());
    }

    // 메뉴 삭제 함수 (없으면 404, 진행 중인 주문에 있으면 409)
    public async Task<ServiceResult<MenuDto>> DeleteMenuAsync(int id)
    {
        var menu = await _db.Menus.FindAsync(id);
        if (menu is null)
        {
            return ServiceResult<MenuDto>.Fail(ServiceErrorType.NotFound, "메뉴를 찾을 수 없어요");
        }

        if (await _db.OrderItems.AnyAsync(i => i.MenuId == id && i.Order.Status != OrderStatus.Done))
        {
            return ServiceResult<MenuDto>.Fail(ServiceErrorType.Conflict, "진행 중인 주문에 있는 메뉴는 삭제할 수 없어요");
        }

        _db.Menus.Remove(menu);
        await _db.SaveChangesAsync();

        return ServiceResult<MenuDto>.Ok(menu.ToDto());
    }

    // 품절 변경 함수 
    public async Task<ServiceResult<MenuDto>> UpdateSoldOutAsync(int id, UpdateSoldOutRequest request)
    {
        var menu = await _db.Menus.FindAsync(id);
        if (menu is null)
        {
            return ServiceResult<MenuDto>.Fail(ServiceErrorType.NotFound, "메뉴를 찾을 수 없어요");
        }

        menu.IsSoldOut = request.IsSoldOut;
        await _db.SaveChangesAsync();

        return ServiceResult<MenuDto>.Ok(menu.ToDto());
    }
}
