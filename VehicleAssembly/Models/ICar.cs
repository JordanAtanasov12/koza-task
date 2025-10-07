using VehicleAssembly.Enums;

namespace VehicleAssembly.Models;

/// <summary>
/// Interface for cars with tire management capabilities
/// </summary>
public interface ICar : IVehicle
{
    ITire CurrentTires { get; }
    void SwitchTires(ITire newTires);
}
