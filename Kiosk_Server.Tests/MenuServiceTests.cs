using Kiosk_Server.Dtos;
using Kiosk_Server.Entities;
using Kiosk_Server.Services;
using Microsoft.EntityFrameworkCore;

namespace Kiosk_Server.Tests;

public class MenuServiceTests : IDisposable
{
    private readonly TestDb _testDb = new();

    // 테스트 끝나면 DB 정리
    public void Dispose()
    {
        _testDb.Dispose();
    }

    // 테스트 대상 서비스
    private MenuService CreateService()
    {
        return new MenuService(_testDb.CreateContext());
    }

    // 카테고리 미리 넣기
    private async Task<Category> AddCategoryAsync(string name)
    {
        await using var db = _testDb.CreateContext();
        var category = new Category { Name = name };
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        return category;
    }

    // 메뉴 미리 넣기
    private async Task<Menu> AddMenuAsync(int categoryId, string name, int price = 3000)
    {
        await using var db = _testDb.CreateContext();
        var menu = new Menu { CategoryId = categoryId, Name = name, Price = price };
        db.Menus.Add(menu);
        await db.SaveChangesAsync();
        return menu;
    }

    // 목록: 카테고리 → Id 순서
    [Fact]
    public async Task GetMenusAsync_OrdersByCategoryThenId()
    {
        var coffee = await AddCategoryAsync("커피");
        var tea = await AddCategoryAsync("티");
        await AddMenuAsync(tea.Id, "녹차");
        await AddMenuAsync(coffee.Id, "아메리카노");
        await AddMenuAsync(coffee.Id, "카페라떼");

        var result = await CreateService().GetMenusAsync();

        Assert.Equal(new[] { "아메리카노", "카페라떼", "녹차" }, result.Select(m => m.Name));
    }

    // 추가: 성공, 공백 제거, 품절 false
    [Fact]
    public async Task CreateMenuAsync_SavesNotSoldOut()
    {
        var coffee = await AddCategoryAsync("커피");

        var result = await CreateService().CreateMenuAsync(new CreateMenuRequest(coffee.Id, " 아인슈페너 ", 4500, null));

        Assert.True(result.IsSuccess);
        Assert.Equal("아인슈페너", result.Value!.Name);
        Assert.Equal(4500, result.Value!.Price);
        Assert.False(result.Value!.IsSoldOut);
        await using var db = _testDb.CreateContext();
        Assert.True(await db.Menus.AnyAsync(m => m.Id == result.Value!.Id));
    }

    // 추가: 없는 카테고리 400
    [Fact]
    public async Task CreateMenuAsync_UnknownCategory_ReturnsBadRequest()
    {
        var result = await CreateService().CreateMenuAsync(new CreateMenuRequest(999, "아인슈페너", 4500, null));

        Assert.Equal(ServiceErrorType.BadRequest, result.Error);
    }

    // 추가: 같은 이름 409
    [Fact]
    public async Task CreateMenuAsync_DuplicateName_ReturnsConflict()
    {
        var coffee = await AddCategoryAsync("커피");
        await AddMenuAsync(coffee.Id, "아메리카노");

        var result = await CreateService().CreateMenuAsync(new CreateMenuRequest(coffee.Id, "아메리카노", 3000, null));

        Assert.Equal(ServiceErrorType.Conflict, result.Error);
    }

    // 수정: 없는 Id 404
    [Fact]
    public async Task UpdateMenuAsync_UnknownId_ReturnsNotFound()
    {
        var coffee = await AddCategoryAsync("커피");

        var result = await CreateService().UpdateMenuAsync(999, new UpdateMenuRequest(coffee.Id, "아메리카노", 3000, null));

        Assert.Equal(ServiceErrorType.NotFound, result.Error);
    }

    // 수정: 없는 카테고리 400
    [Fact]
    public async Task UpdateMenuAsync_UnknownCategory_ReturnsBadRequest()
    {
        var coffee = await AddCategoryAsync("커피");
        var menu = await AddMenuAsync(coffee.Id, "아메리카노");

        var result = await CreateService().UpdateMenuAsync(menu.Id, new UpdateMenuRequest(999, "아메리카노", 3000, null));

        Assert.Equal(ServiceErrorType.BadRequest, result.Error);
    }

    // 수정: 다른 메뉴와 같은 이름 409
    [Fact]
    public async Task UpdateMenuAsync_NameUsedByOther_ReturnsConflict()
    {
        var coffee = await AddCategoryAsync("커피");
        await AddMenuAsync(coffee.Id, "아메리카노");
        var latte = await AddMenuAsync(coffee.Id, "카페라떼");

        var result = await CreateService().UpdateMenuAsync(latte.Id, new UpdateMenuRequest(coffee.Id, "아메리카노", 3000, null));

        Assert.Equal(ServiceErrorType.Conflict, result.Error);
    }

    // 수정: 카테고리·이름·가격·이미지 반영
    [Fact]
    public async Task UpdateMenuAsync_ChangesAllFields()
    {
        var coffee = await AddCategoryAsync("커피");
        var tea = await AddCategoryAsync("티");
        var menu = await AddMenuAsync(coffee.Id, "녹차라떼", 4000);

        var result = await CreateService().UpdateMenuAsync(menu.Id, new UpdateMenuRequest(tea.Id, "말차라떼", 4800, "matcha.png"));

        Assert.True(result.IsSuccess);
        await using var db = _testDb.CreateContext();
        var saved = (await db.Menus.FindAsync(menu.Id))!;
        Assert.Equal(tea.Id, saved.CategoryId);
        Assert.Equal("말차라떼", saved.Name);
        Assert.Equal(4800, saved.Price);
        Assert.Equal("matcha.png", saved.ImageUrl);
    }

    // 삭제: 없는 Id 404
    [Fact]
    public async Task DeleteMenuAsync_UnknownId_ReturnsNotFound()
    {
        var result = await CreateService().DeleteMenuAsync(999);

        Assert.Equal(ServiceErrorType.NotFound, result.Error);
    }

    // 삭제: 성공
    [Fact]
    public async Task DeleteMenuAsync_Removes()
    {
        var coffee = await AddCategoryAsync("커피");
        var menu = await AddMenuAsync(coffee.Id, "아메리카노");

        var result = await CreateService().DeleteMenuAsync(menu.Id);

        Assert.True(result.IsSuccess);
        await using var db = _testDb.CreateContext();
        Assert.False(await db.Menus.AnyAsync(m => m.Id == menu.Id));
    }

    // 품절: 없는 Id 404
    [Fact]
    public async Task UpdateSoldOutAsync_UnknownId_ReturnsNotFound()
    {
        var result = await CreateService().UpdateSoldOutAsync(999, new UpdateSoldOutRequest(true));

        Assert.Equal(ServiceErrorType.NotFound, result.Error);
    }

    // 품절: 켜고 끄기
    [Fact]
    public async Task UpdateSoldOutAsync_TogglesFlag()
    {
        var coffee = await AddCategoryAsync("커피");
        var menu = await AddMenuAsync(coffee.Id, "아메리카노");
        var service = CreateService();

        var on = await service.UpdateSoldOutAsync(menu.Id, new UpdateSoldOutRequest(true));
        Assert.True(on.Value!.IsSoldOut);

        var off = await service.UpdateSoldOutAsync(menu.Id, new UpdateSoldOutRequest(false));
        Assert.False(off.Value!.IsSoldOut);

        await using var db = _testDb.CreateContext();
        Assert.False((await db.Menus.FindAsync(menu.Id))!.IsSoldOut);
    }
}
