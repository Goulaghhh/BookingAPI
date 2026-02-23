using BookingAPI.Core.Entities;
using BookingAPI.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly IBookingRepository _bookingRepository;
    private readonly IRoomRepository _roomRepository;

    public BookingsController(IBookingRepository bookingRepository, IRoomRepository roomRepository)
    {
        _bookingRepository = bookingRepository;
        _roomRepository = roomRepository;
    }

    // GET: api/bookings/user/{userId} – получить все бронирования пользователя
    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserBookings(string userId)
    {
        var bookings = await _bookingRepository.GetUserBookingsAsync(userId);
        return Ok(bookings);
    }

    // GET: api/bookings/{id} – детали бронирования
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var booking = await _bookingRepository.GetByIdAsync(id);
        if (booking == null) return NotFound();
        return Ok(booking);
    }

    // POST: api/bookings – создать бронирование
    [HttpPost]
    public async Task<IActionResult> Create(Booking booking)
    {
        // Проверяем существование комнаты
        var room = await _roomRepository.GetByIdAsync(booking.RoomId);
        if (room == null)
            return BadRequest("Room not found");

        // Проверяем доступность
        var isAvailable = await _bookingRepository.IsRoomAvailableAsync(
            booking.RoomId, booking.CheckInDate, booking.CheckOutDate);
        if (!isAvailable)
            return Conflict("Room is not available for selected dates");

        // Создаём бронирование
        var created = await _bookingRepository.AddAsync(booking);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}