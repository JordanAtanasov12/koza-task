using Moq;
using TireFittingShop.Models;
using TireFittingShop.Services;
using VehicleAssembly.Factories;
using Xunit;

namespace TireFittingShop.Tests.Services;

public class SimulationEngineTests
{
    private readonly Mock<IVehicleFactory> _mockVehicleFactory;
    private readonly Mock<ILogger> _mockLogger;
    private readonly SimulationEngine _simulationEngine;

    public SimulationEngineTests()
    {
        _mockVehicleFactory = new Mock<IVehicleFactory>();
        _mockLogger = new Mock<ILogger>();
        _simulationEngine = new SimulationEngine(_mockVehicleFactory.Object, _mockLogger.Object);
    }

    [Fact]
    public void Constructor_WithNullVehicleFactory_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            new SimulationEngine(null!, _mockLogger.Object));
    }

    [Fact]
    public void Constructor_WithNullLogger_ShouldThrowArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => 
            new SimulationEngine(_mockVehicleFactory.Object, null!));
    }

    [Fact]
    public async Task RunSimulationAsync_ShouldLogSimulationStart()
    {
        // Arrange
        var totalCustomers = 5;
        var mechanicsCount = 2;

        // Act
        await _simulationEngine.RunSimulationAsync(totalCustomers, mechanicsCount);

        // Assert
        _mockLogger.Verify(x => x.LogSimulationStarted(totalCustomers, mechanicsCount), Times.Once);
    }

    [Fact]
    public async Task RunSimulationAsync_ShouldLogSimulationCompleted()
    {
        // Arrange
        var totalCustomers = 1;
        var mechanicsCount = 1;

        // Act
        await _simulationEngine.RunSimulationAsync(totalCustomers, mechanicsCount);

        // Assert
        _mockLogger.Verify(x => x.LogSimulationCompleted(), Times.Once);
    }

    [Fact]
    public async Task RunSimulationAsync_WithCancellation_ShouldThrowTaskCanceledException()
    {
        // Arrange
        var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromMilliseconds(100));

        // Act & Assert
        await Assert.ThrowsAsync<TaskCanceledException>(() => 
            _simulationEngine.RunSimulationAsync(10, 2, cts.Token));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(5, 2)]
    [InlineData(10, 3)]
    public async Task RunSimulationAsync_WithDifferentParameters_ShouldCompleteSuccessfully(
        int totalCustomers, int mechanicsCount)
    {
        // Act
        await _simulationEngine.RunSimulationAsync(totalCustomers, mechanicsCount);

        // Assert
        _mockLogger.Verify(x => x.LogSimulationStarted(totalCustomers, mechanicsCount), Times.Once);
        _mockLogger.Verify(x => x.LogSimulationCompleted(), Times.Once);
    }

    [Fact]
    public async Task RunSimulationAsync_ShouldCreateCorrectNumberOfCustomers()
    {
        // Arrange
        var totalCustomers = 3;
        var mechanicsCount = 1;

        // Act
        await _simulationEngine.RunSimulationAsync(totalCustomers, mechanicsCount);

        // Assert
        _mockLogger.Verify(x => x.LogCustomerArrived(It.IsAny<ICustomer>()), Times.Exactly(totalCustomers));
    }
}
