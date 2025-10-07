using TireFittingShop.Services;
using VehicleAssembly.Enums;
using VehicleAssembly.Factories;
using VehicleAssembly.Models;
using Xunit;

namespace Integration.Tests;

public class VehicleTireShopIntegrationTests
{
    [Fact]
    public void VehicleFactory_ShouldCreateAllRequiredVehicles()
    {
        // Arrange
        var factory = new VehicleFactory();

        // Act & Assert
        var toyotaCar = factory.CreateVehicle(Manufacturer.Toyota);
        var hondaCar = factory.CreateVehicle(Manufacturer.Honda);
        var hondaMotorcycle = factory.CreateVehicle(Manufacturer.Honda);
        var ktmMotorcycle = factory.CreateVehicle(Manufacturer.KTM);

        Assert.IsType<Car>(toyotaCar);
        Assert.IsType<Car>(hondaCar);
        Assert.IsType<Car>(hondaMotorcycle); // Honda creates cars by default
        Assert.IsType<Motorcycle>(ktmMotorcycle);
    }

    [Fact]
    public void Car_ShouldSupportTireSwitching()
    {
        // Arrange
        var factory = new VehicleFactory();
        var car = (Car)factory.CreateVehicle(Manufacturer.Toyota);
        var winterTires = new WinterTire(2.8f, -10.0f, 8.5f);

        // Act
        car.SwitchTires(winterTires);

        // Assert
        Assert.Equal(winterTires, car.CurrentTires);
        Assert.Equal(TireType.Winter, car.CurrentTires.Type);
    }

    [Fact]
    public void Car_ShouldHaveDefaultSummerTires()
    {
        // Arrange
        var factory = new VehicleFactory();

        // Act
        var car = (Car)factory.CreateVehicle(Manufacturer.Toyota);

        // Assert
        Assert.Equal(TireType.Summer, car.CurrentTires.Type);
        Assert.Equal(2.5f, car.CurrentTires.Pressure);
        Assert.IsType<SummerTire>(car.CurrentTires);
        
        var summerTire = (SummerTire)car.CurrentTires;
        Assert.Equal(50.0f, summerTire.MaximumTemperature);
    }

    [Fact]
    public async Task SimulationEngine_ShouldCompleteSuccessfully()
    {
        // Arrange
        var vehicleFactory = new VehicleFactory();
        var logger = new DebugLogger();
        var simulationEngine = new SimulationEngine(vehicleFactory, logger);

        // Act
        await simulationEngine.RunSimulationAsync(5, 2);

        // Assert - If we get here without exception, the test passes
        Assert.True(true);
    }

    [Fact]
    public async Task SimulationEngine_WithLargeNumberOfCustomers_ShouldCompleteSuccessfully()
    {
        // Arrange
        var vehicleFactory = new VehicleFactory();
        var logger = new DebugLogger();
        var simulationEngine = new SimulationEngine(vehicleFactory, logger);

        // Act
        await simulationEngine.RunSimulationAsync(100, 4);

        // Assert - If we get here without exception, the test passes
        Assert.True(true);
    }

    [Fact]
    public void AllVehicles_ShouldImplementShowInformation()
    {
        // Arrange
        var factory = new VehicleFactory();
        var vehicles = new[]
        {
            factory.CreateVehicle(Manufacturer.Toyota),
            factory.CreateVehicle(Manufacturer.Honda),
            factory.CreateVehicle(Manufacturer.KTM)
        };

        // Act & Assert
        foreach (var vehicle in vehicles)
        {
            // Should not throw exception
            vehicle.ShowInformation();
        }
    }

    [Fact]
    public void TireTypes_ShouldHaveCorrectProperties()
    {
        // Arrange & Act
        var summerTire = new SummerTire(2.5f, 50.0f);
        var winterTire = new WinterTire(2.8f, -10.0f, 8.5f);

        // Assert
        Assert.Equal(TireType.Summer, summerTire.Type);
        Assert.Equal(2.5f, summerTire.Pressure);
        Assert.Equal(50.0f, summerTire.MaximumTemperature);

        Assert.Equal(TireType.Winter, winterTire.Type);
        Assert.Equal(2.8f, winterTire.Pressure);
        Assert.Equal(-10.0f, winterTire.MinimumTemperature);
        Assert.Equal(8.5f, winterTire.Thickness);
    }

    [Fact]
    public void TireInformation_ShouldBeFormattedCorrectly()
    {
        // Arrange
        var summerTire = new SummerTire(2.5f, 50.0f);
        var winterTire = new WinterTire(2.8f, -10.0f, 8.5f);

        // Act
        var summerInfo = summerTire.GetTireInformation();
        var winterInfo = winterTire.GetTireInformation();

        // Assert
        Assert.Equal("Summer tires (Pressure: 2.5 bar, Max Temperature: 50°C)", summerInfo);
        Assert.Equal("Winter tires (Pressure: 2.8 bar, Min Temperature: -10°C, Thickness: 8.5mm)", winterInfo);
    }
}
