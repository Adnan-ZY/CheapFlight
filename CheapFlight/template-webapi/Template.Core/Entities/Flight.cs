namespace Template.Core.Entities;

public class Flight
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Airline { get; set; } = string.Empty;
    public string FlightNumber { get; set; } = string.Empty;

    public string Origin { get; set; } = string.Empty;
    public string Destination { get; set; } = string.Empty;

    public DateTime DepartureTime { get; set; }
    public DateTime ArrivalTime { get; set; }

    public decimal Price { get; set; }
    public int Stops { get; set; }

    // Calculated property for duration
    public TimeSpan Duration => ArrivalTime - DepartureTime;
}