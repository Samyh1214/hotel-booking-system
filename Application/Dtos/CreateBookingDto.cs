namespace Application.Dtos
{
    public class CreateBookingDto
    {
        public Guid CustomerId { get; set; }
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
    }
}
