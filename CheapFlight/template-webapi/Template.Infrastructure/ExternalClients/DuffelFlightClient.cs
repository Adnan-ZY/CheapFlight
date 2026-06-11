using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Template.Application.DTOs;
using Template.Application.Interfaces;
using Template.Core.Entities;

namespace Template.Infrastructure.ExternalClients;

public class DuffelFlightClient : IExternalFlightClient
{
    private readonly HttpClient _httpClient;

    public DuffelFlightClient(HttpClient httpClient, IConfiguration configuration)
    {
        var apiKey = configuration["ExternalApis:Duffel:AccessToken"];
        var apiVersion = configuration["ExternalApis:Duffel:Version"] ?? "v2";

        if (string.IsNullOrEmpty(apiKey))
        {
            throw new InvalidOperationException("Duffel API AccessToken is not configured in ExternalApis section.");
        }

        _httpClient = httpClient;
        _httpClient.BaseAddress = new Uri("https://api.duffel.com/");
        _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        _httpClient.DefaultRequestHeaders.Add("Duffel-Version", apiVersion);
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
    }

    public async Task<IEnumerable<Flight>> SearchFlightsAsync(FlightSearchRequest request)
    {
        var requestBody = new
        {
            data = new
            {
                slices = new[]
                {
                    new { origin = request.Origin, destination = request.Destination, departure_date = request.DepartureDate.ToString("yyyy-MM-dd") }
                },
                passengers = new[]
                {
                    new { type = "adult" }
                },
                cabin_class = "economy"
            }
        };

        var response = await _httpClient.PostAsJsonAsync("air/offer_requests", requestBody);

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"Error from Duffel API: {response.StatusCode} - {errorContent}");
            return Enumerable.Empty<Flight>();
        }

        var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var responseObject = await response.Content.ReadFromJsonAsync<JsonElement>(jsonOptions);

        if (responseObject.TryGetProperty("data", out var data) && data.TryGetProperty("offers", out var offers))
        {
            return offers.EnumerateArray().Select(offer => new Flight
            {
                Id = Guid.TryParse(offer.GetProperty("id").GetString(), out var parsedOfferId)
                    ? parsedOfferId
                    : Guid.NewGuid(),
                Airline = offer.GetProperty("owner").GetProperty("name").GetString() ?? "Unknown Airline",
                FlightNumber = offer.GetProperty("slices")[0].GetProperty("segments")[0].GetProperty("operating_carrier_flight_number").GetString() ?? "N/A",
                Origin = offer.GetProperty("slices")[0].GetProperty("origin").GetProperty("iata_code").GetString() ?? request.Origin,
                Destination = offer.GetProperty("slices")[0].GetProperty("destination").GetProperty("iata_code").GetString() ?? request.Destination,
                DepartureTime = offer.GetProperty("slices")[0].GetProperty("segments")[0].GetProperty("departing_at").GetDateTime(),
                ArrivalTime = offer.GetProperty("slices")[0].GetProperty("segments")[0].GetProperty("arriving_at").GetDateTime(),
                Price = decimal.Parse(offer.GetProperty("total_amount").GetString() ?? "0"),
                Stops = offer.GetProperty("slices")[0].GetProperty("segments").GetArrayLength() - 1
            });
        }

        return Enumerable.Empty<Flight>();
    }
}