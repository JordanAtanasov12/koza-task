using Moq;
using TireFittingShop.Models;
using TireFittingShop.Services;
using VehicleAssembly.Enums;
using VehicleAssembly.Models;
using Xunit;

namespace TireFittingShop.Tests.Models;

public class MechanicTests
{
    private readonly Mock<ILogger> _mockLogger;

    public MechanicTests()
    {
        _mockLogger = new Mock<ILogger>();
    }

    [Fact]
    public void Constructor_ShouldSetPropertiesCorrectly()
    {
        // Act
        var mechanic = new Mechanic(1, _mockLogger.Object);

        // Assert
        Assert.Equal(1, mechanic.Id);
        Assert.True(mechanic.IsAvailable);
        Assert.Null(mechanic.CurrentCustomer);
    }

    [Fact]
    public async Task StartServiceAsync_WhenAvailable_ShouldStartService()
    {
        // Arrange
        var mechanic = new Mechanic(1, _mockLogger.Object);
        var customer = new Customer(1, new Car(Manufacturer.Toyota));
        var cancellationToken = CancellationToken.None;

        // Act
        var task = mechanic.StartServiceAsync(customer, cancellationToken);

        // Assert
        Assert.False(mechanic.IsAvailable);
        Assert.Equal(customer, mechanic.CurrentCustomer);
        Assert.True(customer.IsBeingServed);
        Assert.True(customer.ServiceTime.TotalSeconds >= 2.0);
        Assert.True(customer.ServiceTime.TotalSeconds <= 5.0);

        // Wait for service to complete
        await task;

        // Verify service completed
        Assert.True(mechanic.IsAvailable);
        Assert.Null(mechanic.CurrentCustomer);
        Assert.False(customer.IsBeingServed);
        Assert.True(customer.HasLeft);
    }

    [Fact]
    public async Task StartServiceAsync_WhenNotAvailable_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var mechanic = new Mechanic(1, _mockLogger.Object);
        var customer1 = new Customer(1, new Car(Manufacturer.Toyota));
        var customer2 = new Customer(2, new Car(Manufacturer.Honda));
        var cancellationToken = CancellationToken.None;

        // Act
        var firstService = mechanic.StartServiceAsync(customer1, cancellationToken);
        
        // Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => 
            mechanic.StartServiceAsync(customer2, cancellationToken));

        // Cleanup
        await firstService;
    }

    [Fact]
    public async Task StartServiceAsync_ShouldLogServiceEvents()
    {
        // Arrange
        var mechanic = new Mechanic(1, _mockLogger.Object);
        var customer = new Customer(1, new Car(Manufacturer.Toyota));
        var cancellationToken = CancellationToken.None;

        // Act
        await mechanic.StartServiceAsync(customer, cancellationToken);

        // Assert
        _mockLogger.Verify(x => x.LogCustomerServiceStarted(
            It.Is<ICustomer>(c => c.Id == 1), 
            It.Is<int>(id => id == 1), 
            It.IsAny<TimeSpan>()), 
            Times.Once);
        
        _mockLogger.Verify(x => x.LogCustomerLeft(
            It.Is<ICustomer>(c => c.Id == 1)), 
            Times.Once);
    }

    [Fact]
    public async Task StartServiceAsync_WithCancellation_ShouldThrowTaskCanceledException()
    {
        // Arrange
        var mechanic = new Mechanic(1, _mockLogger.Object);
        var customer = new Customer(1, new Car(Manufacturer.Toyota));
        var cts = new CancellationTokenSource();
        cts.CancelAfter(TimeSpan.FromMilliseconds(100)); // Cancel after 100ms

        // Act & Assert
        await Assert.ThrowsAsync<TaskCanceledException>(() => 
            mechanic.StartServiceAsync(customer, cts.Token));
    }
}
