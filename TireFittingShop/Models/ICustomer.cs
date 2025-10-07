using VehicleAssembly.Models;

namespace TireFittingShop.Models;

/// <summary>
/// Interface for customers in the tire fitting shop simulation
/// </summary>
public interface ICustomer
{
    int Id { get; }
    IVehicle Vehicle { get; }
    DateTime ArrivalTime { get; }
    TimeSpan ServiceTime { get; set; }
    bool IsBeingServed { get; set; }
    bool HasLeft { get; set; }
}
