namespace DiscountEngine.Core.Models;

public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public CustomerTier Tier { get; set; }
    public DateTime RegistrationDate { get; set; }

    /// <summary>
    /// Optional promotional coupon code applied to this order.
    /// Null or empty means no coupon.
    /// </summary>
    public string? CouponCode { get; set; }
}
