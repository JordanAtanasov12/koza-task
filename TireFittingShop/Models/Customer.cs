using VehicleAssembly.Models;

namespace TireFittingShop.Models;

/// <summary>
/// Represents a customer in the tire fitting shop simulation
/// </summary>
public class Customer : ICustomer
{
    public int Id { get; }
    public IVehicle Vehicle { get; }
    public DateTime ArrivalTime { get; }
    public TimeSpan ServiceTime { get; set; }
    public bool IsBeingServed { get; set; }
    public bool HasLeft { get; set; }

    public Customer(int id, IVehicle vehicle)
    {
        Id = id;
        Vehicle = vehicle;
        ArrivalTime = DateTime.Now;
        ServiceTime = TimeSpan.Zero;
        IsBeingServed = false;
        HasLeft = false;
    }
}
