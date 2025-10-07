using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TireFittingShop.Services;
using VehicleAssembly.Factories;
using VehicleAssembly.Models;

namespace VehicleTireShopDemo;

class Program
{
    static async Task Main(string[] args)
    {
        // Build configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddCommandLine(args)
            .Build();

        // Build host with dependency injection
        var host = Host.CreateDefaultBuilder(args)
            .ConfigureServices((context, services) =>
            {
                // Register services
                services.AddSingleton<IVehicleFactory, VehicleFactory>();
                services.AddSingleton<ILogger, DebugLogger>();
                services.AddSingleton<ISimulationEngine, SimulationEngine>();
                
                // Register configuration
                services.Configure<SimulationSettings>(
                    configuration.GetSection("SimulationSettings"));
            })
            .Build();

        // Enable debug output to console
        Trace.Listeners.Add(new ConsoleTraceListener());

        Console.WriteLine("=== Vehicle Assembly Demo ===");
        await DemoVehicleAssembly(host.Services);

        Console.WriteLine("\n=== Tire Fitting Shop Simulation Demo ===");
        await DemoTireFittingShop(host.Services, configuration);

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    private static void DemoVehicleAssembly(IServiceProvider services)
    {
        var factory = services.GetRequiredService<IVehicleFactory>();

        // Create different vehicles as specified
        var toyotaCar = factory.CreateVehicle(Manufacturer.Toyota);
        var hondaCar = factory.CreateVehicle(Manufacturer.Honda);
        var hondaMotorcycle = factory.CreateVehicle(Manufacturer.Honda);
        var ktmMotorcycle = factory.CreateVehicle(Manufacturer.KTM);

        Console.WriteLine("Vehicle Information:");
        toyotaCar.ShowInformation();
        hondaCar.ShowInformation();
        hondaMotorcycle.ShowInformation();
        ktmMotorcycle.ShowInformation();

        // Demonstrate tire switching for cars
        if (toyotaCar is ICar car)
        {
            Console.WriteLine("\nTire Switching Demo:");
            Console.WriteLine("Before tire change:");
            car.ShowInformation();

            // Switch to winter tires
            var winterTires = new WinterTire(2.8f, -10.0f, 8.5f);
            car.SwitchTires(winterTires);

            Console.WriteLine("After switching to winter tires:");
            car.ShowInformation();
        }
    }

    private static async Task DemoTireFittingShop(IServiceProvider services, IConfiguration configuration)
    {
        var simulationEngine = services.GetRequiredService<ISimulationEngine>();
        var settings = configuration.GetSection("SimulationSettings");

        // Run simulation with configured parameters
        var defaultCustomerCount = settings.GetValue<int>("DefaultCustomerCount");
        var defaultMechanicCount = settings.GetValue<int>("DefaultMechanicCount");
        var largeCustomerCount = settings.GetValue<int>("LargeSimulationCustomerCount");
        var largeMechanicCount = settings.GetValue<int>("LargeSimulationMechanicCount");

        Console.WriteLine($"Running simulation with {defaultCustomerCount} customers and {defaultMechanicCount} mechanics:");
        await simulationEngine.RunSimulationAsync(defaultCustomerCount, defaultMechanicCount);

        Console.WriteLine($"\nRunning simulation with {largeCustomerCount} customers and {largeMechanicCount} mechanics:");
        await simulationEngine.RunSimulationAsync(largeCustomerCount, largeMechanicCount);
    }
}

public class SimulationSettings
{
    public int DefaultCustomerCount { get; set; } = 5;
    public int DefaultMechanicCount { get; set; } = 2;
    public int LargeSimulationCustomerCount { get; set; } = 100;
    public int LargeSimulationMechanicCount { get; set; } = 4;
    public int ServiceTimeMinSeconds { get; set; } = 2;
    public int ServiceTimeMaxSeconds { get; set; } = 5;
    public int ArrivalDelayMinMilliseconds { get; set; } = 0;
    public int ArrivalDelayMaxMilliseconds { get; set; } = 1000;
}