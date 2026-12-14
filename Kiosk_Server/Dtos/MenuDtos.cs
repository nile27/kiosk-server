using System.ComponentModel.DataAnnotations;

namespace Kiosk_Server.Dtos;

public record CategoryDto(int Id, string Name);


public record CreateCategoryRequest(
    [Required(ErrorMessage = "카테고리 이름을 입력해 주세요")]
    [StringLength(50, ErrorMessage = "카테고리 이름은 50자까지예요")]
    string Name);

public record UpdateCategoryRequest(
    [Required(ErrorMessage = "카테고리 이름을 입력해 주세요")]
    [StringLength(50, ErrorMessage = "카테고리 이름은 50자까지예요")]
    string Name);


public record MenuDto(int Id, int CategoryId, string Name, int Price, string? ImageUrl, bool IsSoldOut);

public record CreateMenuRequest(
    [Range(1, int.MaxValue, ErrorMessage = "카테고리를 골라 주세요")]
    int CategoryId,
    [Required(ErrorMessage = "메뉴 이름을 입력해 주세요")]
    [StringLength(50, ErrorMessage = "메뉴 이름은 50자까지예요")]
    string Name,
    [Range(0, 1_000_000, ErrorMessage = "가격은 0원부터 1,000,000원까지예요")]
    int Price,
    [StringLength(500, ErrorMessage = "이미지 주소는 500자까지예요")]
    string? ImageUrl);

public record UpdateMenuRequest(
    [Range(1, int.MaxValue, ErrorMessage = "카테고리를 골라 주세요")]
    int CategoryId,
    [Required(ErrorMessage = "메뉴 이름을 입력해 주세요")]
    [StringLength(50, ErrorMessage = "메뉴 이름은 50자까지예요")]
    string Name,
    [Range(0, 1_000_000, ErrorMessage = "가격은 0원부터 1,000,000원까지예요")]
    int Price,
    [StringLength(500, ErrorMessage = "이미지 주소는 500자까지예요")]
    string? ImageUrl);

public record UpdateSoldOutRequest(bool IsSoldOut);