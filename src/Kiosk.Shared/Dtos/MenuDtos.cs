namespace Kiosk.Shared.Dtos;

public record CategoryDto(int Id, string Name);

public record MenuDto(int Id, int CategoryId, string Name, int Price, string? ImageUrl, bool IsSoldOut);
