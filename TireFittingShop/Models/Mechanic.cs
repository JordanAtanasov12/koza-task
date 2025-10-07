using System.Diagnostics;
using TireFittingShop.Services;

namespace TireFittingShop.Models;

/// <summary>
/// Represents a mechanic in the tire fitting shop simulation
/// </summary>
public class Mechanic : IMechanic
{
    private readonly Random _random = new();
    private readonly ILogger _logger;

    public int Id { get; }
    public bool IsAvailable { get; private set; } = true;
    public ICustomer? CurrentCustomer { get; private set; }

    public Mechanic(int id, ILogger logger)
    {
        Id = id;
        _logger = logger;
    }

    public async Task StartServiceAsync(ICustomer customer, CancellationToken cancellationToken)
    {
        if (!IsAvailable)
            throw new InvalidOperationException("Mechanic is already serving a customer");

        IsAvailable = false;
        CurrentCustomer = customer;
        customer.IsBeingServed = true;

        // Random service time between 2 and 5 seconds
        var serviceTime = TimeSpan.FromSeconds(_random.Next(2, 6)); // 2-5 seconds inclusive
        customer.ServiceTime = serviceTime;

        _logger.LogCustomerServiceStarted(customer, Id, serviceTime);

        try
        {
            await Task.Delay(serviceTime, cancellationToken);
        }
        finally
        {
            IsAvailable = true;
            CurrentCustomer = null;
            customer.IsBeingServed = false;
            customer.HasLeft = true;

            _logger.LogCustomerLeft(customer);
        }
    }
}
