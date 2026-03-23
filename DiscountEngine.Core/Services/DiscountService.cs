using DiscountEngine.Core.DTO;
using DiscountEngine.Core.Interfaces;
using DiscountEngine.Core.Models;

namespace DiscountEngine.Core.Services;

public class DiscountService : IDiscountService
{
    private DiscountDTO? GetTierDiscount(CustomerTier tier, decimal totalAmount)
    {
        int? tierDiscountPercentage = null;
        switch (tier)
        {
            case CustomerTier.Silver:
                tierDiscountPercentage = 5;
                break;
            case CustomerTier.Gold:
                tierDiscountPercentage = 10;
                break;
            case CustomerTier.Platinum:
                tierDiscountPercentage = 15;
                break;
        };

        if (tierDiscountPercentage.HasValue)
        {
            decimal discount = (totalAmount / 100) * tierDiscountPercentage.Value;
            string reason = $"Customer tier: '{tier}' ({tierDiscountPercentage}% discount)";

            return new DiscountDTO
            {
                Percentage = tierDiscountPercentage.Value,
                Reason = reason,
                Discount = discount
            };
        }
        else
        {
            return null;
        }
    }

    private DiscountDTO? GetAmountDiscount(decimal totalAmount)
    {
        int? amountDiscountPercentage = null;
        if (totalAmount > 200)
        {
            amountDiscountPercentage = 15;
        }
        else if (totalAmount > 100)
        {
            amountDiscountPercentage = 10;
        }
        else if (totalAmount > 50)
        {
            amountDiscountPercentage = 5;
        }

        if (amountDiscountPercentage.HasValue)
        {
            decimal discount = (totalAmount / 100) * amountDiscountPercentage.Value;
            string reason = $"Order amount: ${totalAmount} ({amountDiscountPercentage.Value}% discount)";

            return new DiscountDTO
            {
                Percentage = amountDiscountPercentage.Value,
                Reason = reason,
                Discount = discount
            };
        }
        else
        {
            return null;
        }
    }

    private DiscountDTO? GetCouponDiscount(string? coupon, decimal totalAmount)
    {
        if (string.IsNullOrWhiteSpace(coupon) == false)
        {
            int? couponDiscountPercentage = null;
            if (coupon == "SAVE10")
            {
                couponDiscountPercentage = 10;
            }
            else if (coupon == "SAVE20")
            {
                couponDiscountPercentage = 20;
            }
            else if (coupon == "WELCOME15")
            {
                couponDiscountPercentage = 15;
            }

            if (couponDiscountPercentage.HasValue)
            {
                decimal discount = (totalAmount / 100) * couponDiscountPercentage.Value;
                string reason = $"Order amount: ${totalAmount} ({couponDiscountPercentage.Value}% discount)";

                return new DiscountDTO
                {
                    Percentage = couponDiscountPercentage.Value,
                    Reason = reason,
                    Discount = discount
                };
            }
        }

        return null;
    }

    public DiscountResult Calculate(Order order, Customer customer)
    {
        decimal discount = 0;
        int discountPercentage = 0;
        List<string> reasons = new();
        DiscountDTO? tierDiscount = GetTierDiscount(customer.Tier, order.TotalAmount);
        if (tierDiscount is not null)
        {
            discount += tierDiscount.Discount;
            discountPercentage += tierDiscount.Percentage;
            reasons.Add(tierDiscount.Reason);
        }

        if (DateTime.Now.Subtract(customer.RegistrationDate).TotalDays <= 30)
        {
            int registrationDatePercentage = 10;
            discountPercentage += registrationDatePercentage;
            discount += (order.TotalAmount / 100) * registrationDatePercentage;
            reasons.Add($"New customer: registered within last 30 days ({registrationDatePercentage}% discount)");
        }

        DiscountDTO? amountDiscount = GetAmountDiscount(order.TotalAmount);
        if (amountDiscount is not null)
        {
            discount += amountDiscount.Discount;
            discountPercentage += amountDiscount.Percentage;
            reasons.Add(amountDiscount.Reason);
        }

        DiscountDTO? couponDiscount = GetCouponDiscount(customer.CouponCode, order.TotalAmount);
        if (couponDiscount is not null)
        {
            discount += couponDiscount.Discount;
            discountPercentage += couponDiscount.Percentage;
            reasons.Add(couponDiscount.Reason);
        }

        int maxDiscountPercentage = 30;
        if (discountPercentage > maxDiscountPercentage)
        {
            discountPercentage = maxDiscountPercentage;
            discount = (order.TotalAmount / 100) * discountPercentage;
            reasons.Add($"Capped at thirty percent (30%) discount: ({discountPercentage}% discount)");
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
