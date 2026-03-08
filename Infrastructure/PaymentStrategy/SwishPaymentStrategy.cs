using Application.Abstractions;
using Domain.Enums;


public class SwishPaymentStrategy : IPaymentStrategy
{
    public PaymentStatus ProcessPayment(decimal amount)
    {
        return PaymentStatus.Confirmed;
    }
}