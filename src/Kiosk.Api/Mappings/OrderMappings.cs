using Kiosk.Api.Entities;
using Kiosk.Api.Dtos;

namespace Kiosk.Api.Mappings;

public static class OrderMappings
{
    public static OrderDto ToDto(this Order order) => new(
        order.Id,
        order.OrderNo,
        order.BellNo,
        order.IsTakeout,
        order.TotalAmount,
        order.Status.ToString(),
        order.CreatedAt,
        order.Items
            .Select(i => new OrderItemDto(i.MenuId, i.MenuName, i.UnitPrice, i.Quantity))
            .ToList());
}
