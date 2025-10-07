namespace TireFittingShop.Services;

/// <summary>
/// Interface for collecting simulation metrics
/// </summary>
public interface ISimulationMetrics
{
    void RecordCustomerArrival(int customerId, DateTime arrivalTime);
    void RecordServiceStart(int customerId, int mechanicId, DateTime startTime);
    void RecordServiceComplete(int customerId, DateTime completionTime);
    void RecordSimulationComplete(DateTime endTime);
    
    SimulationStatistics GetStatistics();
}

public class SimulationStatistics
{
    public int TotalCustomers { get; set; }
    public int TotalMechanics { get; set; }
    public TimeSpan TotalSimulationTime { get; set; }
    public TimeSpan AverageServiceTime { get; set; }
    public TimeSpan AverageWaitTime { get; set; }
    public int CustomersServed { get; set; }
    public double Throughput => CustomersServed / TotalSimulationTime.TotalHours;
}
