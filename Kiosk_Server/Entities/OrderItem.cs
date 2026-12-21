namespace Kiosk_Server.Entities;

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public int? MenuId { get; set; }
    public string MenuName { get; set; } = "";
    public int UnitPrice { get; set; }
    public int Quantity { get; set; }

    public Order Order { get; set; } = null!;
    public Menu? Menu { get; set; }
}
