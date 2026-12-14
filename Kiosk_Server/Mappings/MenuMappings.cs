using Kiosk_Server.Dtos;
using Kiosk_Server.Entities;

namespace Kiosk_Server.Mappings;

// 엔티티 -> dto 변환 클래스
public static class MenuMappings
{
    public static CategoryDto ToDto(this Category category)
    {
        return new CategoryDto(category.Id, category.Name);
    }

    public static MenuDto ToDto(this Menu menu)
    {
        return new MenuDto(menu.Id, menu.CategoryId, menu.Name, menu.Price, menu.ImageUrl, menu.IsSoldOut);
    }
}
