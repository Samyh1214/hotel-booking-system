using Domain.Aggregates.Bookings;
using Domain.Interfaces;
using Domain.ValueObjects;

namespace Application.Services
{
    public class BookingService
    {
        private readonly IBookingRepository _repository;
        public BookingService(IBookingRepository repository)
        {
            _repository = repository;
        }
        public async Task CreateBooking(Guid customerId, DateRange stayPeriod)
        {
            var booking = new Booking(customerId, stayPeriod);

            await _repository.AddAsync(booking);
        }
    }
}
