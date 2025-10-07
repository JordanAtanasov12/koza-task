using VehicleAssembly.Enums;

namespace VehicleAssembly.Models;

/// <summary>
/// Interface for tire properties
/// </summary>
public interface ITire
{
    TireType Type { get; }
    float Pressure { get; }
    string GetTireInformation();
}
