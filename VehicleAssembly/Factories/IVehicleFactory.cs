using VehicleAssembly.Enums;
using VehicleAssembly.Models;

namespace VehicleAssembly.Factories;

/// <summary>
/// Interface for vehicle factory following Factory pattern
/// </summary>
public interface IVehicleFactory
{
    IVehicle CreateVehicle(Manufacturer manufacturer);
    bool CanCreateVehicle(Manufacturer manufacturer);
}
