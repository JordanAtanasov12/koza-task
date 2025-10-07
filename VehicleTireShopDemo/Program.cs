using System.Diagnostics;
using TireFittingShop.Services;
using VehicleAssembly.Enums;
using VehicleAssembly.Factories;
using VehicleAssembly.Models;

namespace VehicleTireShopDemo;

class Program
{
    static async Task Main(string[] args)
    {
        // Enable debug output to console
        Trace.Listeners.Add(new ConsoleTraceListener());

        Console.WriteLine("=== Vehicle Assembly Demo ===");
        DemoVehicleAssembly();

        Console.WriteLine("\n=== Tire Fitting Shop Simulation Demo ===");
        await DemoTireFittingShop();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    private static void DemoVehicleAssembly()
    {
        var factory = new VehicleFactory();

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

    private static async Task DemoTireFittingShop()
    {
        var vehicleFactory = new VehicleFactory();
        var logger = new DebugLogger();
        var simulationEngine = new SimulationEngine(vehicleFactory, logger);

        // Run simulation with 5 customers and 2 mechanics (as per example)
        Console.WriteLine("Running simulation with 5 customers and 2 mechanics:");
        await simulationEngine.RunSimulationAsync(5, 2);

        Console.WriteLine("\nRunning simulation with 100 customers and 4 mechanics:");
        await simulationEngine.RunSimulationAsync(100, 4);
    }
}
