using System.Diagnostics;
using TireFittingShop.Models;
using VehicleAssembly.Models;

namespace TireFittingShop.Services;

/// <summary>
/// Logger implementation that outputs to debug console
/// </summary>
public class DebugLogger : ILogger
{
    private readonly DateTime _simulationStartTime = DateTime.Now;

    public void LogCustomerArrived(ICustomer customer)
    {
        var elapsed = (DateTime.Now - _simulationStartTime).TotalSeconds;
        Debug.WriteLine($"{elapsed:F1} Customer {customer.Id} has arrived. Driving a car from {GetVehicleManufacturer(customer.Vehicle)}...");
    }

    public void LogCustomerServiceStarted(ICustomer customer, int mechanicId, TimeSpan serviceTime)
    {
        var elapsed = (DateTime.Now - _simulationStartTime).TotalSeconds;
        Debug.WriteLine($"{elapsed:F1} Customer {customer.Id} car tires are being changed and it will take {serviceTime.TotalSeconds:F1} seconds.");
    }

    public void LogCustomerLeft(ICustomer customer)
    {
        var elapsed = (DateTime.Now - _simulationStartTime).TotalSeconds;
        Debug.WriteLine($"{elapsed:F1} Customer {customer.Id} has left.");
    }

    public void LogSimulationStarted(int totalCustomers, int mechanicsCount)
    {
        Debug.WriteLine($"Starting simulation with {totalCustomers} customers and {mechanicsCount} mechanics.");
    }

    public void LogSimulationCompleted()
    {
        var elapsed = (DateTime.Now - _simulationStartTime).TotalSeconds;
        Debug.WriteLine($"Simulation completed in {elapsed:F1} seconds.");
    }

    private static string GetVehicleManufacturer(IVehicle vehicle)
    {
        // Use reflection to get manufacturer from the vehicle
        var manufacturerProperty = vehicle.GetType().GetProperty("Manufacturer");
        if (manufacturerProperty != null)
        {
            var manufacturer = manufacturerProperty.GetValue(vehicle);
            return manufacturer?.ToString() ?? "Unknown";
        }
        return "Unknown";
    }
}
