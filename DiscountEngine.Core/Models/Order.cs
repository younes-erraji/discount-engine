namespace DiscountEngine.Core.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public List<OrderItem> Items { get; set; } = new();

    /// <summary>
    /// The pre-calculated total value of all items in the order.
    /// Use this value when evaluating discount eligibility and computing amounts.
    /// </summary>
    public decimal TotalAmount { get; set; }
}
