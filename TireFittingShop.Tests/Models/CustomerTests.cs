using TireFittingShop.Models;
using VehicleAssembly.Enums;
using VehicleAssembly.Factories;
using VehicleAssembly.Models;
using Xunit;

namespace TireFittingShop.Tests.Models;

public class CustomerTests
{
    [Fact]
    public void Constructor_ShouldSetPropertiesCorrectly()
    {
        // Arrange
        var vehicle = new Car(Manufacturer.Toyota);
        var customerId = 1;

        // Act
        var customer = new Customer(customerId, vehicle);

        // Assert
        Assert.Equal(customerId, customer.Id);
        Assert.Equal(vehicle, customer.Vehicle);
        Assert.False(customer.IsBeingServed);
        Assert.False(customer.HasLeft);
        Assert.Equal(TimeSpan.Zero, customer.ServiceTime);
    }

    [Fact]
    public void Constructor_ShouldSetArrivalTimeToCurrentTime()
    {
        // Arrange
        var vehicle = new Car(Manufacturer.Honda);
        var beforeCreation = DateTime.Now;

        // Act
        var customer = new Customer(1, vehicle);
        var afterCreation = DateTime.Now;

        // Assert
        Assert.True(customer.ArrivalTime >= beforeCreation);
        Assert.True(customer.ArrivalTime <= afterCreation);
    }

    [Fact]
    public void ServiceTime_ShouldBeSettable()
    {
        // Arrange
        var customer = new Customer(1, new Car(Manufacturer.Toyota));
        var serviceTime = TimeSpan.FromSeconds(3.5);

        // Act
        customer.ServiceTime = serviceTime;

        // Assert
        Assert.Equal(serviceTime, customer.ServiceTime);
    }

    [Fact]
    public void IsBeingServed_ShouldBeSettable()
    {
        // Arrange
        var customer = new Customer(1, new Car(Manufacturer.Toyota));

        // Act
        customer.IsBeingServed = true;

        // Assert
        Assert.True(customer.IsBeingServed);
    }

    [Fact]
    public void HasLeft_ShouldBeSettable()
    {
        // Arrange
        var customer = new Customer(1, new Car(Manufacturer.Toyota));

        // Act
        customer.HasLeft = true;

        // Assert
        Assert.True(customer.HasLeft);
    }
}
