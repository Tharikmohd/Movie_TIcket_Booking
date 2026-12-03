namespace TicketBooking.Models
{
    public class Movies
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public DateOnly ReleaseDate { get; set; }
        public string Genre { get; set; } = string.Empty;
        public int AvailableSeats { get; set; }
        public double Price { get; set; }
        public TimeOnly ShowTime { get; set; }
    }
}
