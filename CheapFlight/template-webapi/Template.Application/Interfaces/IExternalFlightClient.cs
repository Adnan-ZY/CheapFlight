using System.Collections.Generic;
using System.Threading.Tasks;
using Template.Application.DTOs;
using Template.Core.Entities;

namespace Template.Application.Interfaces
{
    public interface IExternalFlightClient
    {
        Task<IEnumerable<Flight>> SearchFlightsAsync(FlightSearchRequest request);
    }
}