using TireFittingShop.Models;
using VehicleAssembly.Enums;
using VehicleAssembly.Factories;
using VehicleAssembly.Models;

namespace TireFittingShop.Services;

/// <summary>
/// Main simulation engine for the tire fitting shop
/// </summary>
public class SimulationEngine : ISimulationEngine
{
    private readonly IVehicleFactory _vehicleFactory;
    private readonly ILogger _logger;
    private readonly Random _random = new();

    public SimulationEngine(IVehicleFactory vehicleFactory, ILogger logger)
    {
        _vehicleFactory = vehicleFactory ?? throw new ArgumentNullException(nameof(vehicleFactory));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task RunSimulationAsync(int totalCustomers, int mechanicsCount, CancellationToken cancellationToken = default)
    {
        _logger.LogSimulationStarted(totalCustomers, mechanicsCount);

        var mechanics = CreateMechanics(mechanicsCount);
        var customers = new List<ICustomer>();
        var customerQueue = new Queue<ICustomer>();
        var completedCustomers = 0;

        // Create customers with random vehicles
        for (int i = 1; i <= totalCustomers; i++)
        {
            var vehicle = CreateRandomVehicle();
            var customer = new Customer(i, vehicle);
            customers.Add(customer);
        }

        // Start customer arrival process
        var arrivalTask = Task.Run(async () =>
        {
            foreach (var customer in customers)
            {
                if (cancellationToken.IsCancellationRequested) break;

                _logger.LogCustomerArrived(customer);
                customerQueue.Enqueue(customer);

                // Random delay between 0 and 1 second
                var delay = TimeSpan.FromMilliseconds(_random.Next(0, 1001));
                await Task.Delay(delay, cancellationToken);
            }
        }, cancellationToken);

        // Start mechanic service process
        var serviceTasks = new List<Task>();
        var serviceSemaphore = new SemaphoreSlim(mechanicsCount, mechanicsCount);

        // Start a background task to process customers
        var serviceProcessorTask = Task.Run(async () =>
        {
            while (completedCustomers < totalCustomers && !cancellationToken.IsCancellationRequested)
            {
                if (customerQueue.Count > 0)
                {
                    var availableMechanic = mechanics.FirstOrDefault(m => m.IsAvailable);
                    if (availableMechanic != null)
                    {
                        var customer = customerQueue.Dequeue();
                        var serviceTask = Task.Run(async () =>
                        {
                            await serviceSemaphore.WaitAsync(cancellationToken);
                            try
                            {
                                await availableMechanic.StartServiceAsync(customer, cancellationToken);
                                Interlocked.Increment(ref completedCustomers);
                            }
                            finally
                            {
                                serviceSemaphore.Release();
                            }
                        }, cancellationToken);
                        serviceTasks.Add(serviceTask);
                    }
                }

                // Small delay to prevent busy waiting
                await Task.Delay(10, cancellationToken);
            }
        }, cancellationToken);

        // Wait for all tasks to complete
        await Task.WhenAll(arrivalTask, serviceProcessorTask);
        
        // Wait for all service tasks to complete
        await Task.WhenAll(serviceTasks);

        _logger.LogSimulationCompleted();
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

    private IVehicle CreateRandomVehicle()
    {
        // Only create cars for this simulation as per requirements
        var manufacturers = new[] { Manufacturer.Toyota, Manufacturer.Honda };
        var randomManufacturer = manufacturers[_random.Next(manufacturers.Length)];
        return _vehicleFactory.CreateVehicle(randomManufacturer);
    }
}
