using System.Collections.Generic;
using System.Threading.Tasks;
using Template.Application.DTOs; // <-- Fixes the 'FlightDto not found' error
using Template.Core.Entities;

namespace Template.Application.Interfaces
{
    public interface IFlightSearchService
    {
        // This now matches your FlightAggregatorService
        Task<IEnumerable<Flight>> SearchFlightsAsync(FlightSearchRequest request);
    }
}