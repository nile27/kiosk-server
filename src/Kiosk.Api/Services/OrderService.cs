using Kiosk.Api.Data;
using Kiosk.Api.Entities;
using Kiosk.Api.Mappings;
using Kiosk.Api.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Kiosk.Api.Services;

public class OrderService : IOrderService
{
    private const int FirstOrderNo = 101;
    private const int MaxSaveAttempts = 3;

    private readonly AppDbContext _db;

    public OrderService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<ServiceResult<OrderDto>> CreateAsync(CreateOrderRequest request)
    {
        if (request.Items is null || request.Items.Count == 0 || request.Items.Any(i => i.Quantity < 1))
        {
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.BadRequest, "주문 항목이 없거나 수량이 올바르지 않습니다.");
        }

        if (string.IsNullOrEmpty(request.BellNo) || request.BellNo.Length > 3 || !request.BellNo.All(char.IsAsciiDigit))
        {
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.BadRequest, "진동벨 번호는 1~3자리 숫자여야 합니다.");
        }

        var menus = await _db.Menus.ToDictionaryAsync(m => m.Id);

        var unknownIds = request.Items.Select(i => i.MenuId).Where(id => !menus.ContainsKey(id)).Distinct().ToList();
        if (unknownIds.Count > 0)
        {
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.BadRequest, $"없는 메뉴입니다: {string.Join(", ", unknownIds)}");
        }

        var soldOutNames = request.Items.Select(i => menus[i.MenuId]).Where(m => m.IsSoldOut).Select(m => m.Name).Distinct().ToList();
        if (soldOutNames.Count > 0)
        {
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.Conflict, $"품절된 메뉴가 있습니다: {string.Join(", ", soldOutNames)}");
        }

        var now = DateTime.Now;
        var order = new Order
        {
            BusinessDate = DateOnly.FromDateTime(now),
            BellNo = request.BellNo,
            IsTakeout = request.IsTakeout,
            Status = OrderStatus.Paid,
            CreatedAt = now,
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

    public async Task<List<OrderDto>> GetActiveAsync()
    {
        var orders = await _db.Orders
            .Include(o => o.Items)
            .Where(o => o.Status != OrderStatus.Done)
            .OrderBy(o => o.CreatedAt)
            .ToListAsync();

        return orders.Select(o => o.ToDto()).ToList();
    }

    public async Task<ServiceResult<OrderDto>> UpdateStatusAsync(int id, string status)
    {
        if (!Enum.TryParse<OrderStatus>(status, ignoreCase: true, out var next) || !Enum.IsDefined(next))
        {
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.BadRequest, $"알 수 없는 상태입니다: {status}");
        }

        var order = await _db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null)
        {
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.NotFound, $"주문을 찾을 수 없습니다: {id}");
        }

        if ((int)next != (int)order.Status + 1)
        {
            return ServiceResult<OrderDto>.Fail(ServiceErrorType.BadRequest, $"{order.Status} 상태에서 {next}(으)로 바꿀 수 없습니다.");
        }

        order.Status = next;
        await _db.SaveChangesAsync();

        return ServiceResult<OrderDto>.Ok(order.ToDto());
    }
}
