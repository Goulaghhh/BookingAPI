using BookingAPI.Core.Entities;
using BookingAPI.Core.Interfaces;
using BookingAPI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingAPI.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _context;
    public BookingRepository(AppDbContext context) => _context = context;

    public async Task<Booking?> GetByIdAsync(int id) =>
        await _context.Bookings.Include(b => b.Room).FirstOrDefaultAsync(b => b.Id == id);

    public async Task<IEnumerable<Booking>> GetUserBookingsAsync(string userId) =>
        await _context.Bookings.Where(b => b.UserId == userId).Include(b => b.Room).ToListAsync();

    public async Task<bool> IsRoomAvailableAsync(int roomId, DateTime checkIn, DateTime checkOut)
    {
        // Проверяем пересечение дат с существующими бронированиями
        return !await _context.Bookings
            .Where(b => b.RoomId == roomId)
            .AnyAsync(b => checkIn < b.CheckOutDate && checkOut > b.CheckInDate);
    }

    public async Task<Booking> AddAsync(Booking booking)
    {
        await _context.Bookings.AddAsync(booking);
        await _context.SaveChangesAsync();
        return booking;
    }
}