using Domain.Aggregates.Bookings;

namespace Domain.Interfaces
{
    public interface IBookingRepository
    {
        Task AddAsync(Booking booking);
        Task<Booking?> GetByIdAsync(Guid id);
    }
}
