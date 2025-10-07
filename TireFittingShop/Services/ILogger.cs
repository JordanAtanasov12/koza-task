using TireFittingShop.Models;

namespace TireFittingShop.Services;

/// <summary>
/// Interface for logging simulation events
/// </summary>
public interface ILogger
{
    void LogCustomerArrived(ICustomer customer);
    void LogCustomerServiceStarted(ICustomer customer, int mechanicId, TimeSpan serviceTime);
    void LogCustomerLeft(ICustomer customer);
    void LogSimulationStarted(int totalCustomers, int mechanicsCount);
    void LogSimulationCompleted();
}
