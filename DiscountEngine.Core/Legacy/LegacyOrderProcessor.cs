using System.Net.Mail;
using DiscountEngine.Core.Models;

namespace DiscountEngine.Core.Legacy;

public class LegacyOrderProcessor
{
    public decimal ProcessOrder(Order order, Customer c, string? coup)
    {
        decimal d = 0;

        if (c.Tier == CustomerTier.None)
        {
        }
        else if (c.Tier == CustomerTier.Silver)
        {
            d = d + (order.TotalAmount * 0.05m);
        }
        else if (c.Tier == CustomerTier.Gold)
        {
            d = d + (order.TotalAmount / 100 * 10);
        }
        else if (c.Tier == CustomerTier.Platinum)
        {
            d = d + (order.TotalAmount / 100 * 15);
        }

        bool x = false;
        if (DateTime.Now.Subtract(c.RegistrationDate).TotalDays < 30)
        {
            x = true;
        }
        if (x == true)
        {
            d = d + (order.TotalAmount / 100 * 10);
        }

        if (order.TotalAmount > 200)
        {
            d = d + (order.TotalAmount / 100 * 15);
        }
        else
        {
            if (order.TotalAmount > 100)
            {
                d = d + (order.TotalAmount / 100 * 10);
            }
            else
            {
                if (order.TotalAmount > 50)
                {
                    d = d + (order.TotalAmount / 100 * 5);
                }
            }
        }

        if (coup != null)
        {
            if (coup != "")
            {
                if (coup == "SAVE10")
                {
                    d = d + (order.TotalAmount * 0.10m);
                }
                else
                {
                    if (coup == "SAVE20")
                    {
                        d = d + (order.TotalAmount * 0.20m);
                    }
                    else
                    {
                        if (coup == "WELCOME15")
                        {
                            d = d + (order.TotalAmount * 0.15m);
                        }
                        else
                        {
                            Console.WriteLine("WARNING: unknown coupon: " + coup);
                        }
                    }
                }
            }
        }

        decimal maxDiscount = order.TotalAmount / 100 * 30;
        if (d > maxDiscount)
        {
            d = maxDiscount;
        }

        decimal finalAmt = order.TotalAmount - d;

        var repo = new LegacyOrderRepository("Server=prod-db01;Database=Orders;User Id=sa;Password=P@ssw0rd1!");
        repo.SaveDiscount(order.Id, d, finalAmt);

        var mailer = new SmtpClient("smtp.internal.company.com");
        var msg = new MailMessage("noreply@company.com", c.Email);
        if (d > 0)
        {
            msg.Subject = "You have a discount on order #" + order.Id;
            msg.Body = "Hi " + c.Name + ",\n\nYou saved " + d.ToString("C") +
                       " on order #" + order.Id + ".\nYour total is " + finalAmt.ToString("C") + ".";
        }
        else
        {
            msg.Subject = "Order #" + order.Id + " confirmed";
            msg.Body = "Hi " + c.Name + ",\n\nYour order total is " + finalAmt.ToString("C") + ".";
        }

        try
        {
            mailer.Send(msg);
        }
        catch
        {
            Console.WriteLine("email failed for order " + order.Id);
        }

        Console.WriteLine("processed order " + order.Id + " disc=" + d + " final=" + finalAmt);

        return finalAmt;
    }
}

internal class LegacyOrderRepository
{
    private readonly string _connectionString;

    public LegacyOrderRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void SaveDiscount(int orderId, decimal discountAmount, decimal finalAmount)
    {
        Console.WriteLine($"[DB:{_connectionString[..20]}...] UPDATE Orders SET DiscountAmount={discountAmount}, FinalAmount={finalAmount} WHERE Id={orderId}");
    }
}
