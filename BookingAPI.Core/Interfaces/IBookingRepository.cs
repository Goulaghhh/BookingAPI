using BookingAPI.Core.Entities;

namespace BookingAPI.Core.Interfaces;

public interface IBookingRepository
{
    Task<Booking?> GetByIdAsync(int id);
    Task<IEnumerable<Booking>> GetUserBookingsAsync(string userId);
    Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut);
    Task<Booking> AddAsync(Booking booking);
    // другие методы по необходимости
}