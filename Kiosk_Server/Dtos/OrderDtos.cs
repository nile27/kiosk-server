using System.ComponentModel.DataAnnotations;

namespace Kiosk_Server.Dtos;

public record CreateOrderItemRequest(
    [Range(1, int.MaxValue, ErrorMessage = "메뉴를 골라 주세요")]
    int MenuId,
    [Range(1, 99, ErrorMessage = "수량은 1개부터 99개까지예요")]
    int Quantity);

public record CreateOrderRequest(
    bool IsTakeout,
    [Required(ErrorMessage = "진동벨 번호를 입력해 주세요")]
    [RegularExpression(@"^\d{1,3}$", ErrorMessage = "진동벨 번호는 숫자 1~3자리예요")]
    string BellNo,
    [Required(ErrorMessage = "주문할 메뉴가 없어요")]
    [MinLength(1, ErrorMessage = "주문할 메뉴가 없어요")]
    List<CreateOrderItemRequest> Items);

public record OrderItemDto(int? MenuId, string MenuName, int UnitPrice, int Quantity);

public record OrderDto(
    int Id,
    int OrderNo,
    string BellNo,
    bool IsTakeout,
    int TotalAmount,
    string Status,
    DateTime CreatedAt,
    List<OrderItemDto> Items);
