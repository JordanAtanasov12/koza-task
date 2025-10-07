using VehicleAssembly.Enums;

namespace VehicleAssembly.Models;

/// <summary>
/// Represents a motorcycle
/// </summary>
public class Motorcycle : BaseVehicle
{
    public Motorcycle(Manufacturer manufacturer) : base(manufacturer, "motorcycle")
    {
    }
}
