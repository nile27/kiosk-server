using Kiosk_Server.Dtos;
using Kiosk_Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kiosk_Server.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ApiControllerBase
{
    private readonly IOrderService _orderService;

    // 생성 함수 (DI가 IOrderService를 넣어 줌)
    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    // 주문 등록 함수 (POST api/orders)
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderRequest request)
    {
        var result = await _orderService.CreateAsync(request);
        if (!result.IsSuccess)
        {
            return ToProblem(result);
        }

        return Created($"/api/orders/{result.Value!.Id}", result.Value);
    }
}
