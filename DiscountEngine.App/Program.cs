using DiscountEngine.Core.Interfaces;
using DiscountEngine.Core.Models;
using DiscountEngine.Core.Services;
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();
services.AddTransient<IDiscountService, DiscountService>();

var provider = services.BuildServiceProvider();
var discountService = provider.GetRequiredService<IDiscountService>();

Console.WriteLine("=== Order Discount Engine ===");
Console.WriteLine();

RunScenario(
    discountService,
    "Scenario 1 — Gold tier, order £150, no coupon",
    new Order { Id = 1, CustomerId = 1, TotalAmount = 150m },
    new Customer
    {
        Id = 1,
        Name = "Alice Smith",
        Email = "alice@example.com",
        Tier = CustomerTier.Gold,
        RegistrationDate = DateTime.UtcNow.AddDays(-365)
    });

RunScenario(
    discountService,
    "Scenario 2 — Platinum, new customer (5 days), order £250, coupon SAVE10",
    new Order { Id = 2, CustomerId = 2, TotalAmount = 250m },
    new Customer
    {
        Id = 2,
        Name = "Bob Jones",
        Email = "bob@example.com",
        Tier = CustomerTier.Platinum,
        RegistrationDate = DateTime.UtcNow.AddDays(-5),
        CouponCode = "SAVE10"
    });

RunScenario(
    discountService,
    "Scenario 3 — None tier, established customer, order £40, no coupon",
    new Order { Id = 3, CustomerId = 3, TotalAmount = 40m },
    new Customer
    {
        Id = 3,
        Name = "Carol White",
        Email = "carol@example.com",
        Tier = CustomerTier.None,
        RegistrationDate = DateTime.UtcNow.AddDays(-730)
    });

RunScenario(
    discountService,
    "Scenario 4 — Silver, order £120, coupon WELCOME15 (combined discount)",
    new Order { Id = 4, CustomerId = 4, TotalAmount = 120m },
    new Customer
    {
        Id = 4,
        Name = "David Brown",
        Email = "david@example.com",
        Tier = CustomerTier.Silver,
        RegistrationDate = DateTime.UtcNow.AddDays(-400),
        CouponCode = "WELCOME15"
    });
RunScenario(
    discountService,
    "Scenario 5 — Platinum, new customer, order £300, coupon SAVE20 (cap at 30%)",
    new Order { Id = 5, CustomerId = 5, TotalAmount = 300m },
    new Customer
    {
        Id = 5,
        Name = "Eve Taylor",
        Email = "eve@example.com",
        Tier = CustomerTier.Platinum,
        RegistrationDate = DateTime.UtcNow.AddDays(-3),
        CouponCode = "SAVE20"
    });

static void RunScenario(IDiscountService svc, string label, Order order, Customer customer)
{
    Console.WriteLine($"┌─ {label}");
    Console.WriteLine($"│  Order total:  £{order.TotalAmount:F2}");
    Console.WriteLine($"│  Tier:         {customer.Tier}");
    Console.WriteLine($"│  Registered:   {customer.RegistrationDate:yyyy-MM-dd} ({(int)(DateTime.UtcNow - customer.RegistrationDate).TotalDays} days ago)");
    Console.WriteLine($"│  Coupon:       {customer.CouponCode ?? "(none)"}");

    try
    {
        var result = svc.Calculate(order, customer);
        Console.WriteLine($"│");
        Console.WriteLine($"│  Discount:     {result.DiscountPercentage}%  →  -£{result.DiscountAmount:F2}");
        Console.WriteLine($"│  Final amount: £{result.FinalAmount:F2}");
        Console.WriteLine($"│  Reasons:      {(result.AppliedReasons.Count > 0 ? string.Join(", ", result.AppliedReasons) : "(none)")}");
    }
    catch (NotImplementedException)
    {
        Console.WriteLine($"│  ⚠  Not implemented yet — see DiscountService.cs");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"│  ✗  Error: {ex.Message}");
    }

    Console.WriteLine($"└─────────────────────────────────────────────────────");
    Console.WriteLine();
}
