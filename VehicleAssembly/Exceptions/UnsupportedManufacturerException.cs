using VehicleAssembly.Enums;

namespace VehicleAssembly.Exceptions;

/// <summary>
/// Exception thrown when attempting to create a vehicle with an unsupported manufacturer
/// </summary>
public class UnsupportedManufacturerException : VehicleAssemblyException
{
    public Manufacturer Manufacturer { get; }

    public UnsupportedManufacturerException(Manufacturer manufacturer) 
        : base($"Unsupported manufacturer: {manufacturer}")
    {
        Manufacturer = manufacturer;
    }
}
