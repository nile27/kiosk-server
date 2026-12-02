using Kiosk.Api.Services;
using Kiosk.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace Kiosk.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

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

    [HttpGet("active")]
    public async Task<ActionResult<List<OrderDto>>> GetActive()
    {
        return await _orderService.GetActiveAsync();
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<OrderDto>> UpdateStatus(int id, UpdateOrderStatusRequest request)
    {
        var result = await _orderService.UpdateStatusAsync(id, request.Status);
        if (!result.IsSuccess)
        {
            return ToProblem(result);
        }

        return Ok(result.Value);
    }

    private ObjectResult ToProblem<T>(ServiceResult<T> result)
    {
        var statusCode = result.Error switch
        {
            ServiceErrorType.NotFound => StatusCodes.Status404NotFound,
            ServiceErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status400BadRequest,
        };

        return Problem(detail: result.Message, statusCode: statusCode);
    }
}
