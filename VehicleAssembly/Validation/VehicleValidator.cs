using VehicleAssembly.Models;

namespace VehicleAssembly.Validation;

/// <summary>
/// Validator for vehicle operations
/// </summary>
public static class VehicleValidator
{
    /// <summary>
    /// Validates that a vehicle is not null
    /// </summary>
    /// <param name="vehicle">The vehicle to validate</param>
    /// <exception cref="ArgumentNullException">Thrown when vehicle is null</exception>
    public static void ValidateVehicle(IVehicle? vehicle)
    {
        if (vehicle == null)
            throw new ArgumentNullException(nameof(vehicle), "Vehicle cannot be null");
    }

    /// <summary>
    /// Validates that a car is not null
    /// </summary>
    /// <param name="car">The car to validate</param>
    /// <exception cref="ArgumentNullException">Thrown when car is null</exception>
    public static void ValidateCar(ICar? car)
    {
        if (car == null)
            throw new ArgumentNullException(nameof(car), "Car cannot be null");
    }

    /// <summary>
    /// Validates tire pressure is within acceptable range
    /// </summary>
    /// <param name="pressure">The tire pressure to validate</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when pressure is out of range</exception>
    public static void ValidateTirePressure(float pressure)
    {
        if (pressure < 0.5f || pressure > 5.0f)
            throw new ArgumentOutOfRangeException(nameof(pressure), 
                "Tire pressure must be between 0.5 and 5.0 bar");
    }

    /// <summary>
    /// Validates temperature is within acceptable range
    /// </summary>
    /// <param name="temperature">The temperature to validate</param>
    /// <param name="parameterName">The name of the parameter for error messages</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when temperature is out of range</exception>
    public static void ValidateTemperature(float temperature, string parameterName)
    {
        if (temperature < -50.0f || temperature > 100.0f)
            throw new ArgumentOutOfRangeException(parameterName, 
                $"{parameterName} must be between -50.0 and 100.0°C");
    }
}
