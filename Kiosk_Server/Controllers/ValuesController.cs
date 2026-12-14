using Kiosk_Server.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kiosk_Server.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    // 에러 상태 변경 함수 - 401/404/409
    protected ObjectResult ToProblem<T>(ServiceResult<T> result)
    {
        var statusCode = result.Error switch
        {
            ServiceErrorType.BadRequest => StatusCodes.Status400BadRequest,
            ServiceErrorType.NotFound => StatusCodes.Status404NotFound,
            _ => StatusCodes.Status409Conflict,
        };

        return Problem(detail: result.Message, statusCode: statusCode);
    }
}