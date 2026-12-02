namespace Kiosk.Api.Entities;

public class Order
{
    public int Id { get; set; }
    public DateOnly BusinessDate { get; set; }
    public int OrderNo { get; set; }
    public string BellNo { get; set; } = "";
    public bool IsTakeout { get; set; }
    public int TotalAmount { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }

    public List<OrderItem> Items { get; set; } = new();
}
