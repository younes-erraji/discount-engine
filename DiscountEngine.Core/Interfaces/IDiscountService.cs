using DiscountEngine.Core.Models;

namespace DiscountEngine.Core.Interfaces;

/// <summary>
/// Calculates the applicable discount for a given order and customer.
/// </summary>
public interface IDiscountService
{
    /// <summary>
    /// Evaluates all applicable discount rules for the given order and customer,
    /// combines them (capped at 30%), and returns the result.
    /// </summary>
    /// <param name="order">The order being placed.</param>
    /// <param name="customer">The customer placing the order.</param>
    /// <returns>
    /// A <see cref="DiscountResult"/> containing the final discount percentage,
    /// discount amount, final payable amount, and the reasons each discount was applied.
    /// </returns>
    DiscountResult Calculate(Order order, Customer customer);
}
