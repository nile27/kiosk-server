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
