using Kiosk_Server.Dtos;

namespace Kiosk_Server.Services;
public interface IMenuService
{

    Task<List<CategoryDto>> GetCategoriesAsync();
    Task<ServiceResult<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request);
    Task<ServiceResult<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryRequest request);
    Task<ServiceResult<CategoryDto>> DeleteCategoryAsync(int id);

    Task<List<MenuDto>> GetMenusAsync();
    Task<ServiceResult<MenuDto>> CreateMenuAsync(CreateMenuRequest request);
    Task<ServiceResult<MenuDto>> UpdateMenuAsync(int id, UpdateMenuRequest request);
    Task<ServiceResult<MenuDto>> DeleteMenuAsync(int id);
    Task<ServiceResult<MenuDto>> UpdateSoldOutAsync(int id, UpdateSoldOutRequest request);

}