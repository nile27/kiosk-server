namespace Kiosk_Server.Services;

public enum ServiceErrorType
{
    None,
    BadRequest,
    NotFound,
    Conflict,
}

public record ServiceResult<T>(T? Value, ServiceErrorType Error, string? Message)
{
    public bool IsSuccess => Error == ServiceErrorType.None;
    public static ServiceResult<T> Ok(T value) => new(value, ServiceErrorType.None, null);

    public static ServiceResult<T> Fail(ServiceErrorType error, string message) => new(default, error, message);
}
