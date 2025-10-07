using VehicleAssembly.Enums;
using VehicleAssembly.Models;
using Xunit;

namespace VehicleAssembly.Tests.Models;

public class SummerTireTests
{
    [Fact]
    public void Constructor_ShouldSetPropertiesCorrectly()
    {
        // Arrange
        var pressure = 2.5f;
        var maxTemperature = 50.0f;

        // Act
        var tire = new SummerTire(pressure, maxTemperature);

        // Assert
        Assert.Equal(TireType.Summer, tire.Type);
        Assert.Equal(pressure, tire.Pressure);
        Assert.Equal(maxTemperature, tire.MaximumTemperature);
    }

    [Fact]
    public void GetTireInformation_ShouldReturnFormattedString()
    {
        // Arrange
        var tire = new SummerTire(2.5f, 50.0f);

        // Act
        var result = tire.GetTireInformation();

        // Assert
        Assert.Equal("Summer tires (Pressure: 2.5 bar, Max Temperature: 50°C)", result);
    }

    [Theory]
    [InlineData(1.0f, 30.0f)]
    [InlineData(3.0f, 60.0f)]
    [InlineData(2.5f, 50.0f)]
    public void GetTireInformation_ShouldFormatDifferentValuesCorrectly(float pressure, float maxTemp)
    {
        // Arrange
        var tire = new SummerTire(pressure, maxTemp);

        // Act
        var result = tire.GetTireInformation();

        // Assert
        Assert.Contains($"Pressure: {pressure} bar", result);
        Assert.Contains($"Max Temperature: {maxTemp}°C", result);
        Assert.Contains("Summer tires", result);
    }
}
