using System.Diagnostics;
using VehicleAssembly.Enums;
using VehicleAssembly.Models;
using VehicleAssembly.Tests.Helpers;
using Xunit;

namespace VehicleAssembly.Tests.Models;

public class MotorcycleTests
{
    [Theory]
    [InlineData(Manufacturer.Honda)]
    [InlineData(Manufacturer.KTM)]
    public void Constructor_ShouldCreateMotorcycleWithCorrectManufacturer(Manufacturer manufacturer)
    {
        // Act
        var motorcycle = new Motorcycle(manufacturer);

        // Assert
        Assert.NotNull(motorcycle);
    }

    [Fact]
    public void ShowInformation_ShouldOutputMotorcycleInformation()
    {
        // Arrange
        var motorcycle = new Motorcycle(Manufacturer.Honda);
        var traceListener = new StringTraceListener();
        Trace.Listeners.Add(traceListener);

        try
        {
            // Act
            motorcycle.ShowInformation();

            // Assert
            var output = traceListener.ToString();
            Assert.Contains("Driving a motorcycle from Honda", output);
        }
        finally
        {
            Trace.Listeners.Remove(traceListener);
        }
    }

    [Fact]
    public void ShowInformation_ForKTM_ShouldOutputCorrectManufacturer()
    {
        // Arrange
        var motorcycle = new Motorcycle(Manufacturer.KTM);
        var traceListener = new StringTraceListener();
        Trace.Listeners.Add(traceListener);

        try
        {
            // Act
            motorcycle.ShowInformation();

            // Assert
            var output = traceListener.ToString();
            Assert.Contains("Driving a motorcycle from KTM", output);
        }
        finally
        {
            Trace.Listeners.Remove(traceListener);
        }
    }
}
