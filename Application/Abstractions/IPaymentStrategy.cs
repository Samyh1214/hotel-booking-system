using Domain.Enums;

namespace Application.Abstractions
{
    public interface IPaymentStrategy
    {
        PaymentStatus ProcessPayment(decimal amount);
    }
}
