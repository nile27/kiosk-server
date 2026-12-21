using Kiosk_Server.Data;
using Kiosk_Server.Dtos;
using Kiosk_Server.Entities;
using Kiosk_Server.Mappings;
using Microsoft.EntityFrameworkCore;

namespace Kiosk_Server.Services;

public class OrderService : IOrderService
{
    private const int FirstOrderNo = 101;
    private const int MaxSaveAttempts = 3;

    private readonly AppDbContext _db;
    private readonly TimeProvider _time;

    // 생성 함수 (DI가 AppDbContext, TimeProvider를 넣어 줌)
    public OrderService(AppDbContext db, TimeProvider time)
    {
        _db = db;
        _time = time;
    }

    // 주문 등록 함수 (DB 가격으로 합계, 날짜별 주문번호, 없는 메뉴 400, 품절 409)
    public async Task<ServiceResult<OrderDto>> CreateAsync(CreateOrderRequest request)
    {
        var menus = await _db.Menus.ToDictionaryAsync(m => m.Id);

        var unknownIds = request.Items
            .Select(i => i.MenuId)
            .Distinct()
            .Where(id => !menus.ContainsKey(id))
            .ToList();
        if (unknownIds.Count > 0)
        {
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.BadRequest, $"없는 메뉴가 있어요: {string.Join(", ", unknownIds)}");
        }

        var soldOutNames = request.Items
            .Select(i => menus[i.MenuId])
            .Distinct()
            .Where(m => m.IsSoldOut)
            .Select(m => m.Name)
            .ToList();
        if (soldOutNames.Count > 0)
        {
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.Conflict, $"품절된 메뉴가 있어요: {string.Join(", ", soldOutNames)}");
        }

        var now = _time.GetLocalNow();
        var order = new Order
        {
            BusinessDate = now.Date,
            BellNo = request.BellNo,
            IsTakeout = request.IsTakeout,
            Status = OrderStatus.Paid,
            CreatedAt = now.DateTime,
        };

        foreach (var item in request.Items)
        {
            var menu = menus[item.MenuId];
            order.Items.Add(new OrderItem
            {
                MenuId = menu.Id,
                MenuName = menu.Name,
                UnitPrice = menu.Price,
                Quantity = item.Quantity,
            });
        }

        order.TotalAmount = order.Items.Sum(i => i.UnitPrice * i.Quantity);
        _db.Orders.Add(order);

        for (var attempt = 1; ; attempt++)
        {
            var lastNo = await _db.Orders
                .Where(o => o.BusinessDate == order.BusinessDate)
                .MaxAsync(o => (int?)o.OrderNo);
            order.OrderNo = (lastNo ?? FirstOrderNo - 1) + 1;

            try
            {
                await _db.SaveChangesAsync();
                break;
            }
            catch (DbUpdateException) when (attempt < MaxSaveAttempts)
            {
            }
        }

        return ServiceResult<OrderDto>.Ok(order.ToDto());
    }
}
