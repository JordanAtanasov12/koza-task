using VehicleAssembly.Enums;
using VehicleAssembly.Factories;
using VehicleAssembly.Models;
using Xunit;

namespace VehicleAssembly.Tests.Factories;

public class VehicleFactoryTests
{
    private readonly VehicleFactory _factory;

    public VehicleFactoryTests()
    {
        _factory = new VehicleFactory();
    }

    [Theory]
    [InlineData(Manufacturer.Toyota, typeof(Car))]
    [InlineData(Manufacturer.Honda, typeof(Car))]
    [InlineData(Manufacturer.KTM, typeof(Motorcycle))]
    public void CreateVehicle_ShouldReturnCorrectVehicleType(Manufacturer manufacturer, Type expectedType)
    {
        // Act
        var vehicle = _factory.CreateVehicle(manufacturer);

        // Assert
        Assert.NotNull(vehicle);
        Assert.IsType(expectedType, vehicle);
    }

    [Fact]
    public void CreateVehicle_WithUnsupportedManufacturer_ShouldThrowArgumentException()
    {
        // Arrange
        var unsupportedManufacturer = (Manufacturer)999;

        // Act & Assert
        Assert.Throws<ArgumentException>(() => _factory.CreateVehicle(unsupportedManufacturer));
    }

    [Theory]
    [InlineData(Manufacturer.Toyota)]
    [InlineData(Manufacturer.Honda)]
    [InlineData(Manufacturer.KTM)]
    public void CanCreateVehicle_WithSupportedManufacturers_ShouldReturnTrue(Manufacturer manufacturer)
    {
        // Act
        var result = _factory.CanCreateVehicle(manufacturer);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void CanCreateVehicle_WithUnsupportedManufacturer_ShouldReturnFalse()
    {
        // Arrange
        var unsupportedManufacturer = (Manufacturer)999;

        // Act
        var result = _factory.CanCreateVehicle(unsupportedManufacturer);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void CreateVehicle_ShouldCreateCarsWithDefaultSummerTires()
    {
        // Act
        var toyotaCar = _factory.CreateVehicle(Manufacturer.Toyota);
        var hondaCar = _factory.CreateVehicle(Manufacturer.Honda);

        // Assert
        Assert.IsType<Car>(toyotaCar);
        Assert.IsType<Car>(hondaCar);
        
        var toyotaCarTyped = (Car)toyotaCar;
        var hondaCarTyped = (Car)hondaCar;
        
        Assert.Equal(TireType.Summer, toyotaCarTyped.CurrentTires.Type);
        Assert.Equal(TireType.Summer, hondaCarTyped.CurrentTires.Type);
        Assert.Equal(2.5f, toyotaCarTyped.CurrentTires.Pressure);
        Assert.Equal(2.5f, hondaCarTyped.CurrentTires.Pressure);
    }
}
