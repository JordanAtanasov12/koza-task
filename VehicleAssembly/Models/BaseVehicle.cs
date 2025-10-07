using System.Diagnostics;
using VehicleAssembly.Enums;

namespace VehicleAssembly.Models;

/// <summary>
/// Base class for all vehicles providing common functionality
/// </summary>
public abstract class BaseVehicle : IVehicle
{
    protected Manufacturer Manufacturer { get; }
    protected string VehicleType { get; }

    protected BaseVehicle(Manufacturer manufacturer, string vehicleType)
    {
        Manufacturer = manufacturer;
        VehicleType = vehicleType;
    }

    public virtual void ShowInformation()
    {
        Debug.WriteLine($"Driving a {VehicleType} from {Manufacturer}.");
    }
}
