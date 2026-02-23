namespace BookingAPI.Core.Entities;

public class Room
{
    public int Id { get; set; }
    public string Class { get; set; } = string.Empty; // например, "Lux", "Standard"
    public decimal PricePerNight { get; set; }
    public string Description { get; set; } = string.Empty;
    public int Capacity { get; set; } // вместимость (опционально)
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}