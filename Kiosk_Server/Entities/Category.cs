namespace Kiosk_Server.Entities;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public List<Menu> Menus { get; set; } = new();
}