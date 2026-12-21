using Kiosk_Server.Dtos;
using Kiosk_Server.Entities;

namespace Kiosk_Server.Mappings;

public static class OrderMappings
{
    // 주문 Entity → Dto 변환 함수 (항목 포함)
    public static OrderDto ToDto(this Order order)
    {
        return new OrderDto(
            order.Id,
            order.OrderNo,
            order.BellNo,
            order.IsTakeout,
            order.TotalAmount,
            order.Status.ToString(),
            order.CreatedAt,
            order.Items.Select(i => new OrderItemDto(i.MenuId, i.MenuName, i.UnitPrice, i.Quantity)).ToList());
    }
}
