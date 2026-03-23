namespace DiscountEngine.Core.Models;

public class DiscountResult
{
    /// <summary>
    /// The total discount percentage applied (0–30). Example: 15 means 15%.
    /// </summary>
    public decimal DiscountPercentage { get; set; }

    /// <summary>
    /// The monetary amount discounted from the order total.
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// The final amount the customer pays after discount.
    /// </summary>
    public decimal FinalAmount { get; set; }

    /// <summary>
    /// Human-readable list of reasons why each discount was applied.
    /// Empty if no discount was applied.
    /// </summary>
    public List<string> AppliedReasons { get; set; } = new();
}
