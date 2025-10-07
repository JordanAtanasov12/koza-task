using System.Diagnostics;
using VehicleAssembly.Enums;

namespace VehicleAssembly.Models;

/// <summary>
/// Represents a car with tire management capabilities
/// </summary>
public class Car : BaseVehicle, ICar
{
    public ITire CurrentTires { get; private set; }

    public Car(Manufacturer manufacturer) : base(manufacturer, "car")
    {
        // Default summer tires as specified
        CurrentTires = new SummerTire(2.5f, 50.0f);
    }

    public override void ShowInformation()
    {
        base.ShowInformation();
        Debug.WriteLine($"Current tires: {CurrentTires.GetTireInformation()}");
    }

    public void SwitchTires(ITire newTires)
    {
        CurrentTires = newTires ?? throw new ArgumentNullException(nameof(newTires));
    }
}
