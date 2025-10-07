namespace TireFittingShop.Services;

/// <summary>
/// Interface for the tire fitting shop simulation engine
/// </summary>
public interface ISimulationEngine
{
    Task RunSimulationAsync(int totalCustomers, int mechanicsCount, CancellationToken cancellationToken = default);
}
