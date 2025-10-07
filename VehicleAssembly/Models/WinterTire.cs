using VehicleAssembly.Enums;

namespace VehicleAssembly.Models;

/// <summary>
/// Represents winter tire with pressure, minimum temperature and thickness properties
/// </summary>
public class WinterTire : ITire
{
    public TireType Type => TireType.Winter;
    public float Pressure { get; }
    public float MinimumTemperature { get; }
    public float Thickness { get; }

    public WinterTire(float pressure, float minimumTemperature, float thickness)
    {
        Pressure = pressure;
        MinimumTemperature = minimumTemperature;
        Thickness = thickness;
    }

    public string GetTireInformation()
    {
        return $"Winter tires (Pressure: {Pressure} bar, Min Temperature: {MinimumTemperature}°C, Thickness: {Thickness}mm)";
    }
}
