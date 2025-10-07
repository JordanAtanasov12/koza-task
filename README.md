# Vehicle Assembly and Tire Fitting Shop Simulation

This solution implements a vehicle assembly system and a multithreaded tire fitting shop simulation following SOLID principles and best practices.

## Project Structure

### VehicleAssembly
Contains the core vehicle and tire models:
- **Models**: `IVehicle`, `ICar`, `BaseVehicle`, `Car`, `Motorcycle`
- **Tires**: `ITire`, `SummerTire`, `WinterTire`
- **Enums**: `Manufacturer`, `TireType`
- **Factories**: `IVehicleFactory`, `VehicleFactory`

### TireFittingShop
Contains the simulation engine for the tire fitting shop:
- **Models**: `ICustomer`, `Customer`, `IMechanic`, `Mechanic`
- **Services**: `ISimulationEngine`, `SimulationEngine`, `ILogger`, `DebugLogger`

### VehicleTireShopDemo
Console application demonstrating both assemblies.

## Features Implemented

### Vehicle Assembly
- ✅ Support for Toyota and Honda cars
- ✅ Support for Honda and KTM motorcycles
- ✅ `ShowInformation()` method with debug output
- ✅ Tire switching functionality for cars
- ✅ Summer tires (pressure, max temperature)
- ✅ Winter tires (pressure, min temperature, thickness)
- ✅ Default summer tires (2.5 bar, 50°C)

### Tire Fitting Shop Simulation
- ✅ Multithreaded real-time simulation
- ✅ Configurable customer count and mechanic count
- ✅ Random service time (2-5 seconds)
- ✅ Random arrival delay (0-1 second)
- ✅ Real-time debug logging
- ✅ Sequential customer arrival
- ✅ Concurrent tire changing

## SOLID Principles Applied

### Single Responsibility Principle (SRP)
- Each class has a single, well-defined responsibility
- `Car` handles car-specific functionality
- `Mechanic` handles service operations
- `Logger` handles logging concerns

### Open/Closed Principle (OCP)
- `IVehicle` interface allows extension without modification
- `ITire` interface supports new tire types
- Factory pattern enables new vehicle types

### Liskov Substitution Principle (LSP)
- All vehicle implementations can be used interchangeably
- `BaseVehicle` provides common functionality
- Interface contracts are properly maintained

### Interface Segregation Principle (ISP)
- Separate interfaces for different concerns (`IVehicle`, `ICar`, `ITire`)
- Clients only depend on methods they use

### Dependency Inversion Principle (DIP)
- High-level modules depend on abstractions
- Dependency injection through constructors
- Factory pattern for object creation

## Running the Application

1. Build the solution:
   ```bash
   dotnet build
   ```

2. Run the demo:
   ```bash
   dotnet run --project VehicleTireShopDemo
   ```

3. The application will:
   - Demonstrate vehicle creation and tire switching
   - Run a simulation with 5 customers and 2 mechanics
   - Run a simulation with 100 customers and 4 mechanics

## Example Output

```
=== Vehicle Assembly Demo ===
Vehicle Information:
Driving a car from Toyota.
Current tires: Summer tires (Pressure: 2.5 bar, Max Temperature: 50°C)
Driving a car from Honda.
Current tires: Summer tires (Pressure: 2.5 bar, Max Temperature: 50°C)
Driving a motorcycle from Honda.
Driving a motorcycle from KTM.

Tire Switching Demo:
Before tire change:
Driving a car from Toyota.
Current tires: Summer tires (Pressure: 2.5 bar, Max Temperature: 50°C)
After switching to winter tires:
Driving a car from Toyota.
Current tires: Winter tires (Pressure: 2.8 bar, Min Temperature: -10°C, Thickness: 8.5mm)

=== Tire Fitting Shop Simulation Demo ===
Running simulation with 5 customers and 2 mechanics:
0.2 Customer 1 has arrived. Driving a car from Toyota...
0.2 Customer 1 car tires are being changed and it will take 2.3 seconds.
...
```

## Design Patterns Used

- **Factory Pattern**: `VehicleFactory` for creating vehicles
- **Strategy Pattern**: Different tire types with common interface
- **Observer Pattern**: Logging system for simulation events
- **Semaphore**: Controlling concurrent mechanic operations
- **Async/Await**: Non-blocking simulation execution
