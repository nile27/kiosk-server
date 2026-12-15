using Kiosk_Server.Dtos;
using Kiosk_Server.Entities;
using Kiosk_Server.Services;
using Microsoft.EntityFrameworkCore;

namespace Kiosk_Server.Tests;

public class CategoryServiceTests : IDisposable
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
    private async Task AddMenuAsync(int categoryId, string name)
    {
        await using var db = _testDb.CreateContext();
        db.Menus.Add(new Menu { CategoryId = categoryId, Name = name, Price = 3000 });
        await db.SaveChangesAsync();
    }

    // 목록: Id 순서
    [Fact]
    public async Task GetCategoriesAsync_ReturnsInIdOrder()
    {
        await AddCategoryAsync("커피");
        await AddCategoryAsync("티");

        var result = await CreateService().GetCategoriesAsync();

        Assert.Equal(new[] { "커피", "티" }, result.Select(c => c.Name));
    }

    // 추가: 성공, 앞뒤 공백 제거
    [Fact]
    public async Task CreateCategoryAsync_TrimsNameAndSaves()
    {
        var result = await CreateService().CreateCategoryAsync(new CreateCategoryRequest("  스무디  "));

        Assert.True(result.IsSuccess);
        Assert.Equal("스무디", result.Value!.Name);
        await using var db = _testDb.CreateContext();
        Assert.True(await db.Categories.AnyAsync(c => c.Id == result.Value!.Id && c.Name == "스무디"));
    }

    // 추가: 같은 이름 409
    [Fact]
    public async Task CreateCategoryAsync_DuplicateName_ReturnsConflict()
    {
        await AddCategoryAsync("커피");

        var result = await CreateService().CreateCategoryAsync(new CreateCategoryRequest("커피"));

        Assert.Equal(ServiceErrorType.Conflict, result.Error);
    }

    // 수정: 없는 Id 404
    [Fact]
    public async Task UpdateCategoryAsync_UnknownId_ReturnsNotFound()
    {
        var result = await CreateService().UpdateCategoryAsync(999, new UpdateCategoryRequest("커피"));

        Assert.Equal(ServiceErrorType.NotFound, result.Error);
    }

    // 수정: 다른 카테고리와 같은 이름 409
    [Fact]
    public async Task UpdateCategoryAsync_NameUsedByOther_ReturnsConflict()
    {
        await AddCategoryAsync("커피");
        var tea = await AddCategoryAsync("티");

        var result = await CreateService().UpdateCategoryAsync(tea.Id, new UpdateCategoryRequest("커피"));

        Assert.Equal(ServiceErrorType.Conflict, result.Error);
    }

    // 수정: 자기 이름 그대로면 성공
    [Fact]
    public async Task UpdateCategoryAsync_SameOwnName_Succeeds()
    {
        var coffee = await AddCategoryAsync("커피");

        var result = await CreateService().UpdateCategoryAsync(coffee.Id, new UpdateCategoryRequest("커피"));

        Assert.True(result.IsSuccess);
    }

    // 수정: DB에 반영
    [Fact]
    public async Task UpdateCategoryAsync_ChangesName()
    {
        var coffee = await AddCategoryAsync("커피");

        var result = await CreateService().UpdateCategoryAsync(coffee.Id, new UpdateCategoryRequest(" 원두커피 "));

        Assert.True(result.IsSuccess);
        await using var db = _testDb.CreateContext();
        Assert.Equal("원두커피", (await db.Categories.FindAsync(coffee.Id))!.Name);
    }

    // 삭제: 없는 Id 404
    [Fact]
    public async Task DeleteCategoryAsync_UnknownId_ReturnsNotFound()
    {
        var result = await CreateService().DeleteCategoryAsync(999);

        Assert.Equal(ServiceErrorType.NotFound, result.Error);
    }

    // 삭제: 메뉴 있으면 409, 그대로 남음
    [Fact]
    public async Task DeleteCategoryAsync_HasMenus_ReturnsConflict()
    {
        var coffee = await AddCategoryAsync("커피");
        await AddMenuAsync(coffee.Id, "아메리카노");

        var result = await CreateService().DeleteCategoryAsync(coffee.Id);

        Assert.Equal(ServiceErrorType.Conflict, result.Error);
        await using var db = _testDb.CreateContext();
        Assert.True(await db.Categories.AnyAsync(c => c.Id == coffee.Id));
    }

    // 삭제: 빈 카테고리 성공
    [Fact]
    public async Task DeleteCategoryAsync_Empty_Removes()
    {
        var coffee = await AddCategoryAsync("커피");

        var result = await CreateService().DeleteCategoryAsync(coffee.Id);

        Assert.True(result.IsSuccess);
        await using var db = _testDb.CreateContext();
        Assert.False(await db.Categories.AnyAsync(c => c.Id == coffee.Id));
    }
}
