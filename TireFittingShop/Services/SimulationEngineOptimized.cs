using System.Collections.Concurrent;
using System.Diagnostics;
using TireFittingShop.Models;
using VehicleAssembly.Enums;
using VehicleAssembly.Factories;
using VehicleAssembly.Models;

namespace TireFittingShop.Services;

/// <summary>
/// Optimized simulation engine with better performance characteristics
/// </summary>
public class SimulationEngineOptimized : ISimulationEngine
{
    private readonly IVehicleFactory _vehicleFactory;
    private readonly ILogger _logger;
    private readonly Random _random = new();
    private readonly ConcurrentQueue<ICustomer> _customerQueue = new();
    private readonly SemaphoreSlim _serviceSemaphore;

    public SimulationEngineOptimized(IVehicleFactory vehicleFactory, ILogger logger, int maxConcurrency = 4)
    {
        _vehicleFactory = vehicleFactory ?? throw new ArgumentNullException(nameof(vehicleFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _serviceSemaphore = new SemaphoreSlim(maxConcurrency, maxConcurrency);
    }

    public async Task RunSimulationAsync(int totalCustomers, int mechanicsCount, CancellationToken cancellationToken = default)
    {
        using var activity = new Activity("SimulationEngine.RunSimulation");
        activity.Start();
        
        _logger.LogSimulationStarted(totalCustomers, mechanicsCount);

        try
        {
            var mechanics = CreateMechanics(mechanicsCount);
            var customers = CreateCustomers(totalCustomers);
            var completedCustomers = 0;

            // Start customer arrival process
            var arrivalTask = ProcessCustomerArrivals(customers, cancellationToken);

            // Start service processing
            var serviceTasks = new List<Task>();
            var serviceProcessor = ProcessServices(mechanics, cancellationToken);

            // Wait for all customers to arrive
            await arrivalTask;

            // Wait for all services to complete
            await serviceProcessor;

            _logger.LogSimulationCompleted();
        }
        finally
        {
            activity.Stop();
        }
    }

    private async Task ProcessCustomerArrivals(IEnumerable<ICustomer> customers, CancellationToken cancellationToken)
    {
        foreach (var customer in customers)
        {
            if (cancellationToken.IsCancellationRequested) break;

            _logger.LogCustomerArrived(customer);
            _customerQueue.Enqueue(customer);

            // Random delay between 0 and 1 second
            var delay = TimeSpan.FromMilliseconds(_random.Next(0, 1001));
            await Task.Delay(delay, cancellationToken);
        }
    }

    private async Task ProcessServices(List<IMechanic> mechanics, CancellationToken cancellationToken)
    {
        var serviceTasks = new List<Task>();

        while (!cancellationToken.IsCancellationRequested)
        {
            if (_customerQueue.TryDequeue(out var customer))
            {
                var availableMechanic = mechanics.FirstOrDefault(m => m.IsAvailable);
                if (availableMechanic != null)
                {
                    var serviceTask = ProcessCustomerService(availableMechanic, customer, cancellationToken);
                    serviceTasks.Add(serviceTask);
                }
                else
                {
                    // No available mechanic, put customer back in queue
                    _customerQueue.Enqueue(customer);
                    await Task.Delay(10, cancellationToken); // Small delay to prevent busy waiting
                }
            }
            else
            {
                // No customers in queue, check if we're done
                if (serviceTasks.All(t => t.IsCompleted))
                    break;
                
                await Task.Delay(10, cancellationToken);
            }
        }

        await Task.WhenAll(serviceTasks);
    }

    private async Task ProcessCustomerService(IMechanic mechanic, ICustomer customer, CancellationToken cancellationToken)
    {
        await _serviceSemaphore.WaitAsync(cancellationToken);
        try
        {
            await mechanic.StartServiceAsync(customer, cancellationToken);
        }
        finally
        {
            _serviceSemaphore.Release();
        }
    }

    private List<IMechanic> CreateMechanics(int count)
    {
        var mechanics = new List<IMechanic>();
        for (int i = 1; i <= count; i++)
        {
            mechanics.Add(new Mechanic(i, _logger));
        }
        return mechanics;
    }

    private List<ICustomer> CreateCustomers(int count)
    {
        var customers = new List<ICustomer>();
        for (int i = 1; i <= count; i++)
        {
            var vehicle = CreateRandomVehicle();
            customers.Add(new Customer(i, vehicle));
        }
        return customers;
    }

    private IVehicle CreateRandomVehicle()
    {
        var manufacturers = new[] { Manufacturer.Toyota, Manufacturer.Honda };
        var randomManufacturer = manufacturers[_random.Next(manufacturers.Length)];
        return _vehicleFactory.CreateVehicle(randomManufacturer);
    }

    public void Dispose()
    {
        _serviceSemaphore?.Dispose();
    }
}
