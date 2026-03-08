namespace Domain.ValueObjects
{
    public class DateRange
    {
        public DateTime CheckIn { get; }
        public DateTime CheckOut { get; }
        public DateRange(DateTime checkIn, DateTime checkOut)
        {
            if (checkOut <= checkIn)
                throw new ArgumentException("Check-out must be after check-in");

            CheckIn = checkIn;
            CheckOut = checkOut;
        }
        public int Nights => (CheckOut - CheckIn).Days;
    }
}
