using Kiosk_Server.Dtos;

namespace Kiosk_Server.Services;
public interface IMenuService
{
    Task<List<CategoryDto>> GetCategoriesAsync();
    Task<ServiceResult<CategoryDto>> CreateCategoryAsync(CreateCategoryRequest request);
    Task<ServiceResult<CategoryDto>> UpdateCategoryAsync(int id, UpdateCategoryRequest request);
    Task<ServiceResult<CategoryDto>> DeleteCategoryAsync(int id);
}