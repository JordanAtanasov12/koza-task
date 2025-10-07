using TireFittingShop.Models;

namespace TireFittingShop.Models;

/// <summary>
/// Interface for mechanics in the tire fitting shop simulation
/// </summary>
public interface IMechanic
{
    int Id { get; }
    bool IsAvailable { get; }
    ICustomer? CurrentCustomer { get; }
    Task StartServiceAsync(ICustomer customer, CancellationToken cancellationToken);
}
