using System;
using Template.Core.Enums;

namespace Template.Application.DTOs
{
    public class FlightSearchRequest
    {
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime DepartureDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int Passengers { get; set; } = 1;

        // Using the Enums here
        public CabinClass Cabin { get; set; } = CabinClass.Economy;
        public SortBy SortOption { get; set; } = SortBy.Cheapest;

        public decimal? MaxPrice { get; set; }
        public int? MaxStops { get; set; }
        public string? PreferredAirline { get; set; }
    }
}