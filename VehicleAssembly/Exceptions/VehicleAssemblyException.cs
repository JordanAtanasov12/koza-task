namespace VehicleAssembly.Exceptions;

/// <summary>
/// Base exception for Vehicle Assembly operations
/// </summary>
public abstract class VehicleAssemblyException : Exception
{
    protected VehicleAssemblyException(string message) : base(message)
    {
    }

    protected VehicleAssemblyException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
