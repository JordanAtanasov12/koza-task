using VehicleAssembly.Enums;
using VehicleAssembly.Models;
using Xunit;

namespace VehicleAssembly.Tests.Models;

public class WinterTireTests
{
    [Fact]
    public void Constructor_ShouldSetPropertiesCorrectly()
    {
        // Arrange
        var pressure = 2.8f;
        var minTemperature = -10.0f;
        var thickness = 8.5f;

        // Act
        var tire = new WinterTire(pressure, minTemperature, thickness);

        // Assert
        Assert.Equal(TireType.Winter, tire.Type);
        Assert.Equal(pressure, tire.Pressure);
        Assert.Equal(minTemperature, tire.MinimumTemperature);
        Assert.Equal(thickness, tire.Thickness);
    }

    [Fact]
    public void GetTireInformation_ShouldReturnFormattedString()
    {
        // Arrange
        var tire = new WinterTire(2.8f, -10.0f, 8.5f);

        // Act
        var result = tire.GetTireInformation();

        // Assert
        Assert.Equal("Winter tires (Pressure: 2.8 bar, Min Temperature: -10°C, Thickness: 8.5mm)", result);
    }

    [Theory]
    [InlineData(2.0f, -20.0f, 10.0f)]
    [InlineData(3.5f, 0.0f, 6.0f)]
    [InlineData(2.8f, -10.0f, 8.5f)]
    public void GetTireInformation_ShouldFormatDifferentValuesCorrectly(float pressure, float minTemp, float thickness)
    {
        // Arrange
        var tire = new WinterTire(pressure, minTemp, thickness);

        // Act
        var result = tire.GetTireInformation();

        // Assert
        Assert.Contains($"Pressure: {pressure} bar", result);
        Assert.Contains($"Min Temperature: {minTemp}°C", result);
        Assert.Contains($"Thickness: {thickness}mm", result);
        Assert.Contains("Winter tires", result);
    }
}
