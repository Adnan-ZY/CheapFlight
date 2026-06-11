using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Template.Application.DTOs;
using Template.Application.Interfaces;
using Template.Core.Entities;
using Template.Core.Enums;

namespace Template.Application.Services
{
    public class FlightAggregatorService : IFlightSearchService
    {
        // Notice: We inject the INTERFACE, not the Duffel class directly!
        private readonly IExternalFlightClient _flightClient;

        public FlightAggregatorService(IExternalFlightClient flightClient)
        {
            _flightClient = flightClient;
        }

        public async Task<IEnumerable<Flight>> SearchFlightsAsync(FlightSearchRequest request)
        {
            var flights = await _flightClient.SearchFlightsAsync(request);

            if (request.MaxPrice.HasValue)
                flights = flights.Where(f => f.Price <= request.MaxPrice.Value);

            if (request.MaxStops.HasValue)
                flights = flights.Where(f => f.Stops <= request.MaxStops.Value);

            if (!string.IsNullOrEmpty(request.PreferredAirline))
                flights = flights.Where(f => f.Airline.Contains(request.PreferredAirline, System.StringComparison.OrdinalIgnoreCase));

            var sortedFlights = request.SortOption switch
            {
                SortBy.Cheapest => flights.OrderBy(f => f.Price),
                SortBy.Fastest => flights.OrderBy(f => f.Duration),
                SortBy.Best => flights.OrderBy(f => f.Price).ThenBy(f => f.Duration),
                _ => flights.OrderBy(f => f.Price)
            };

            return sortedFlights;
        }
    }
}