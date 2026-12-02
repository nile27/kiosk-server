namespace Kiosk.Api.Entities;

public class Menu
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string Name { get; set; } = "";
    public int Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsSoldOut { get; set; }
    public int SortOrder { get; set; }

    public Category? Category { get; set; }
}
