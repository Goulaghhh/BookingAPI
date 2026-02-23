namespace BookingAPI.Core.Entities;

public class Booking
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public Room? Room { get; set; }
    public string UserId { get; set; } = string.Empty; // упрощённо – строковый идентификатор пользователя
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;
}