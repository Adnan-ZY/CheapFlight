using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Template.Application.DTOs;
using Template.Application.Interfaces;
using Template.Infrastructure.Data;
// Add this to have access to the Notification entity
using Template.Core.Entities;

namespace Template.Infrastructure.BackgroundServices;

public class FlightCheckWorker : BackgroundService
{
    private readonly ILogger<FlightCheckWorker> _logger;
    private readonly IServiceProvider _serviceProvider;

    public FlightCheckWorker(ILogger<FlightCheckWorker> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("FlightCheckWorker starting up.");

        while (!stoppingToken.IsCancellationRequested)
        {
            _logger.LogInformation("FlightCheckWorker running at: {time}", DateTimeOffset.Now);
            await CheckFlightPrices(stoppingToken);
            _logger.LogInformation("FlightCheckWorker finished run. Waiting for next cycle.");

            // For testing, we keep it fast. For production, change this to hours.
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }
    }

    private async Task CheckFlightPrices(CancellationToken stoppingToken)
    {
        using (var scope = _serviceProvider.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var flightSearchService = scope.ServiceProvider.GetRequiredService<IFlightSearchService>();

            var alerts = dbContext.PriceAlerts.ToList();
            if (alerts.Any())
            {
                _logger.LogInformation("Found {count} price alerts to check.", alerts.Count);
            }

            foreach (var alert in alerts)
            {
                if (stoppingToken.IsCancellationRequested) break;

                _logger.LogInformation("Checking alert for {Origin}-{Destination} for user {UserId}",
                    alert.Origin, alert.Destination, alert.UserId);

                var searchRequest = new FlightSearchRequest
                {
                    Origin = alert.Origin,
                    Destination = alert.Destination,
                    DepartureDate = alert.DepartureDate
                };

                var flights = await flightSearchService.SearchFlightsAsync(searchRequest);
                var cheapestFlight = flights.OrderBy(f => f.Price).FirstOrDefault();

                if (cheapestFlight != null && cheapestFlight.Price < alert.PriceThreshold)
                {
                    _logger.LogWarning("!!! Price Alert Triggered for User {UserId} !!!", alert.UserId);
                    _logger.LogWarning("Flight from {Origin} to {Destination} is now {Price}, which is below the threshold of {Threshold}!",
                        cheapestFlight.Origin, cheapestFlight.Destination, cheapestFlight.Price, alert.PriceThreshold);

                    // --- START OF NEW CODE ---
                    // 1. Create a descriptive message for the user.
                    var notificationMessage = $"Price Alert: Flight from {cheapestFlight.Origin} to {cheapestFlight.Destination} " +
                                              $"is now ${cheapestFlight.Price}, which is below your threshold of ${alert.PriceThreshold}.";

                    // 2. Create the Notification entity.
                    var newNotification = new Notification
                    {
                        UserId = alert.UserId,
                        Message = notificationMessage,
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow
                    };

                    // 3. Add it to the database and save.
                    await dbContext.Notifications.AddAsync(newNotification, stoppingToken);
                    await dbContext.SaveChangesAsync(stoppingToken);

                    _logger.LogInformation("Saved new notification {NotificationId} for user {UserId}.", newNotification.Id, alert.UserId);
                    // --- END OF NEW CODE ---
                }
            }
        }
    }
}