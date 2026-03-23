using DiscountEngine.Core.Interfaces;
using DiscountEngine.Core.Models;

namespace DiscountEngine.Core.Services;

public class DiscountService : IDiscountService
{
    public DiscountResult Calculate(Order order, Customer customer)
    {
        List<string> reasons = new();
        int discountPercentage = 0;
        switch (customer.Tier)
        {
            case CustomerTier.Silver:
                discountPercentage = 5;
                break;
            case CustomerTier.Gold:
                discountPercentage = 10;
                break;
            case CustomerTier.Platinum:
                discountPercentage = 15;
                break;
        };

        decimal discount = 0;
        if (discountPercentage != 0)
        {
            discount = order.TotalAmount / (100 * discountPercentage);
            reasons.Add($"Customer tier: '{nameof(customer.Tier)}' (${discountPercentage}% discount)");
        }

        if (DateTime.Now.Subtract(customer.RegistrationDate).TotalDays <= 30)
        {
            int registrationDatePercentage = 10;
            discountPercentage += registrationDatePercentage;
            discount = discount + (order.TotalAmount / (100 * registrationDatePercentage));
            reasons.Add($"New customer: registered within last 30 days (${registrationDatePercentage}% discount)");
        }

        int amountPercentage = 0;
        if (order.TotalAmount > 200)
        {
            amountPercentage = 15;
        }
        else if (order.TotalAmount > 100)
        {
            amountPercentage = 10;
        }
        else if (order.TotalAmount > 50)
        {
            amountPercentage = 5;
        }

        if (amountPercentage != 0)
        {
            discountPercentage += amountPercentage;
            discount = discount + (order.TotalAmount / (100 * amountPercentage));
            reasons.Add($"Order amount: ${order.TotalAmount} (${amountPercentage}% discount)");
        }

        if (string.IsNullOrWhiteSpace(customer.CouponCode) == false)
        {
            int couponPercentage = 0;
            if (customer.CouponCode == "SAVE10")
            {
                couponPercentage = 10;
            }
            else if (customer.CouponCode == "SAVE20")
            {
                couponPercentage = 20;
            }
            else if (customer.CouponCode == "WELCOME15")
            {
                couponPercentage = 15;
            }

            if (couponPercentage != 0)
            {
                reasons.Add($"Coupon code: '{customer.CouponCode}' (${couponPercentage}% discount)");
                discount = discount + (order.TotalAmount / (100 * couponPercentage));
                discountPercentage += couponPercentage;
            }
        }

        int maxDiscountPercentage = 30;
        if (discountPercentage > maxDiscountPercentage)
        {
            discountPercentage = maxDiscountPercentage;
            discount = (order.TotalAmount / (100 * discountPercentage));
            reasons.Add($"Capped at thirty percent (30%) discount: (${discountPercentage}% discount)");
        }

        return new DiscountResult
        {
            DiscountAmount = discount,
            FinalAmount = order.TotalAmount - discount,
            DiscountPercentage = discountPercentage,
            AppliedReasons = reasons
        };
    }
}
