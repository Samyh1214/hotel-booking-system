using Domain.Enums;
using Domain.ValueObjects;

namespace Domain.Aggregates.Bookings
{
    public class Booking
    {
        public Guid BookingId { get; private set; }
        public Guid CustomerId { get; private set; }
        public DateRange StayPeriod { get; private set; }
        public BookingStatus Status { get; private set; }
        public Booking(Guid customerId, DateRange stayPeriod)
        {
            BookingId = Guid.NewGuid();
            CustomerId = customerId;
            StayPeriod = stayPeriod;
            Status = BookingStatus.Pending;
        }

        public void Confirm()
        {
            Status = BookingStatus.Confirmed;
        }

        public void Cancel()
        {
            Status = BookingStatus.Cancelled;
        }
        public bool IsActive()
        {
            return Status == BookingStatus.Confirmed;
        }
    }
}