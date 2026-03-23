using DiscountEngine.Core.Models;
using System.Net.Mail;

namespace DiscountEngine.Core.Legacy;

public class OrderProcessor
{
    private decimal GetDiscountForCustomerTier(Order order, Customer customer, string? coup)
    {
        decimal discount = customer.Tier switch
        {
            CustomerTier.Silver => order.TotalAmount / (100 * 5),
            CustomerTier.Gold => order.TotalAmount / (100 * 10),
            CustomerTier.Platinum => order.TotalAmount / (100 * 15),
            _ => 0
        };

        if (DateTime.Now.Subtract(customer.RegistrationDate).TotalDays < 30)
        {
            discount = discount + (order.TotalAmount / (100 * 10));
        }

        int percentage = 0;
        if (order.TotalAmount > 200)
        {
            percentage = 15;
        }
        else if (order.TotalAmount > 100)
        {
            percentage = 10;
        }
        else if (order.TotalAmount > 50)
        {
            percentage = 5;
        }

        if (percentage != 0)
            discount = discount + (order.TotalAmount / (100 * percentage));

        if (string.IsNullOrWhiteSpace(coup) == false)
        {
            if (coup == "SAVE10")
            {
                discount = discount + (order.TotalAmount * 0.10m);
            }
            else if (coup == "SAVE20")
            {
                discount = discount + (order.TotalAmount * 0.20m);
            }
            else if (coup == "WELCOME15")
            {
                discount = discount + (order.TotalAmount * 0.15m);
            }
            else
            {
                Console.WriteLine($"WARNING: unknown coupon: {coup}");
            }
        }

        decimal maxDiscount = order.TotalAmount / (100 * 30);
        if (discount > maxDiscount)
        {
            discount = maxDiscount;
        }
        else
        {

        }

            return discount;
    }

    public decimal ProcessOrder(Order order, Customer customer, string? coup)
    {
        decimal discount = GetDiscountForCustomerTier(order, customer, coup);
        decimal finalAmount = order.TotalAmount - discount;

        OrderRepository orderRepository = new OrderRepository("Server=prod-db01;Database=Orders;User Id=sa;Password=P@ssw0rd1!");
        orderRepository.SaveDiscount(order.Id, discount, finalAmount);

        SendMail(order, customer, discount, finalAmount);
        Console.WriteLine($"processed order {order.Id} disc={discount} final={finalAmount}");

        return finalAmount;
    }

    private void SendMail(Order order, Customer customer, decimal discount, decimal finalAmount)
    {
        SmtpClient mailer = new SmtpClient("smtp.internal.company.com");
        MailMessage message = new MailMessage("noreply@company.com", customer.Email);
        if (discount > 0)
        {
            message.Subject = $"You have a discount on order #{order.Id}";
            message.Body = $"""
                Hi {customer.Name},

                You saved {discount.ToString("C")} on order #{order.Id}.
                Your total is {finalAmount.ToString("C")}.
                """;
        }
        else
        {
            message.Subject = $"Order #{order.Id} confirmed";
            message.Body = $"""
                Hi {customer.Name},
                
                Your order total is {finalAmount.ToString("C")}.
                """;
        }

        try
        {
            mailer.Send(message);
        }
        catch
        {
            Console.WriteLine($"email failed for order {order.Id}");
        }
    }
}

internal class OrderRepository
{
    private readonly string _connectionString;

    public OrderRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void SaveDiscount(int orderId, decimal discountAmount, decimal finalAmount)
    {
        Console.WriteLine($"[DB:{_connectionString[..20]}...] UPDATE Orders SET DiscountAmount={discountAmount}, FinalAmount={finalAmount} WHERE Id={orderId}");
    }
}
