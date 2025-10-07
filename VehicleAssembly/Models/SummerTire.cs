using VehicleAssembly.Enums;

namespace VehicleAssembly.Models;

/// <summary>
/// Represents summer tire with pressure and maximum temperature properties
/// </summary>
public class SummerTire : ITire
{
    public TireType Type => TireType.Summer;
    public float Pressure { get; }
    public float MaximumTemperature { get; }

    public SummerTire(float pressure, float maximumTemperature)
    {
        Pressure = pressure;
        MaximumTemperature = maximumTemperature;
    }

    public string GetTireInformation()
    {
        return $"Summer tires (Pressure: {Pressure} bar, Max Temperature: {MaximumTemperature}°C)";
    }
}
