# ADR-001: SOLID Principles Implementation

## Status
Accepted

## Context
The Vehicle Assembly and Tire Fitting Shop simulation requires a robust, maintainable architecture that demonstrates senior-level C# development skills.

## Decision
Implement SOLID principles throughout the codebase:

- **Single Responsibility Principle (SRP)**: Each class has one reason to change
- **Open/Closed Principle (OCP)**: Open for extension, closed for modification
- **Liskov Substitution Principle (LSP)**: Derived classes must be substitutable for base classes
- **Interface Segregation Principle (ISP)**: Clients should not depend on interfaces they don't use
- **Dependency Inversion Principle (DIP)**: Depend on abstractions, not concretions

## Consequences

### Positive
- High maintainability and testability
- Easy to extend with new vehicle types
- Clear separation of concerns
- Reduced coupling between components

### Negative
- Slightly more complex initial design
- More interfaces and abstractions

## Implementation Details
- `IVehicle` interface for all vehicles
- `ICar` interface for car-specific functionality
- `ITire` interface for tire implementations
- Factory pattern for vehicle creation
- Dependency injection for service composition
