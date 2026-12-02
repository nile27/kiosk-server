using Kiosk.Api.Dtos;

namespace Kiosk.Api.Services;

public interface IOrderService
{
    Task<ServiceResult<OrderDto>> CreateAsync(CreateOrderRequest request);
    Task<List<OrderDto>> GetActiveAsync();
    Task<ServiceResult<OrderDto>> UpdateStatusAsync(int id, string status);
}
