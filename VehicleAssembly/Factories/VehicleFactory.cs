using VehicleAssembly.Enums;
using VehicleAssembly.Models;

namespace VehicleAssembly.Factories;

/// <summary>
/// Factory for creating vehicles based on manufacturer and type requirements
/// </summary>
public class VehicleFactory : IVehicleFactory
{
    public IVehicle CreateVehicle(Manufacturer manufacturer)
    {
        return manufacturer switch
        {
            Manufacturer.Toyota => new Car(manufacturer),
            Manufacturer.Honda => new Car(manufacturer), // Honda makes both cars and motorcycles, defaulting to car
            Manufacturer.KTM => new Motorcycle(manufacturer),
            _ => throw new ArgumentException($"Unsupported manufacturer: {manufacturer}", nameof(manufacturer))
        };
    }

    public bool CanCreateVehicle(Manufacturer manufacturer)
    {
        return manufacturer switch
        {
            Manufacturer.Toyota => true,
            Manufacturer.Honda => true,
            Manufacturer.KTM => true,
            _ => false
        };
    }
}
