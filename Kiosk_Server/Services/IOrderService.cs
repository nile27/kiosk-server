using Kiosk_Server.Dtos;

namespace Kiosk_Server.Services;

public interface IOrderService
{
    Task<ServiceResult<OrderDto>> CreateAsync(CreateOrderRequest request);
}
