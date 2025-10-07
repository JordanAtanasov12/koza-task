using System.Diagnostics;
using VehicleAssembly.Enums;
using VehicleAssembly.Models;
using VehicleAssembly.Tests.Helpers;
using Xunit;

namespace VehicleAssembly.Tests.Models;

public class CarTests
{
    [Theory]
    [InlineData(Manufacturer.Toyota)]
    [InlineData(Manufacturer.Honda)]
    public void Constructor_ShouldCreateCarWithDefaultSummerTires(Manufacturer manufacturer)
    {
        // Act
        var car = new Car(manufacturer);

        // Assert
        Assert.NotNull(car.CurrentTires);
        Assert.Equal(TireType.Summer, car.CurrentTires.Type);
        Assert.Equal(2.5f, car.CurrentTires.Pressure);
        Assert.IsType<SummerTire>(car.CurrentTires);
    }

    [Fact]
    public void SwitchTires_ShouldUpdateCurrentTires()
    {
        // Arrange
        var car = new Car(Manufacturer.Toyota);
        var winterTires = new WinterTire(2.8f, -10.0f, 8.5f);

        // Act
        car.SwitchTires(winterTires);

        // Assert
        Assert.Equal(winterTires, car.CurrentTires);
        Assert.Equal(TireType.Winter, car.CurrentTires.Type);
    }

    [Fact]
    public void SwitchTires_WithNullTires_ShouldThrowArgumentNullException()
    {
        // Arrange
        var car = new Car(Manufacturer.Toyota);

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => car.SwitchTires(null!));
    }

    [Fact]
    public void ShowInformation_ShouldOutputVehicleAndTireInformation()
    {
        // Arrange
        var car = new Car(Manufacturer.Toyota);
        var traceListener = new StringTraceListener();
        Trace.Listeners.Add(traceListener);

        try
        {
            // Act
            car.ShowInformation();

            // Assert
            var output = traceListener.ToString();
            Assert.Contains("Driving a car from Toyota", output);
            Assert.Contains("Current tires:", output);
            Assert.Contains("Summer tires", output);
        }
        finally
        {
            Trace.Listeners.Remove(traceListener);
        }
    }

    [Fact]
    public void ShowInformation_AfterTireSwitch_ShouldShowNewTireInformation()
    {
        // Arrange
        var car = new Car(Manufacturer.Honda);
        var winterTires = new WinterTire(3.0f, -15.0f, 9.0f);
        car.SwitchTires(winterTires);
        
        var traceListener = new StringTraceListener();
        Trace.Listeners.Add(traceListener);

        try
        {
            // Act
            car.ShowInformation();

            // Assert
            var output = traceListener.ToString();
            Assert.Contains("Driving a car from Honda", output);
            Assert.Contains("Winter tires", output);
            Assert.Contains("Pressure: 3 bar", output);
        }
        finally
        {
            Trace.Listeners.Remove(traceListener);
        }
    }
}
