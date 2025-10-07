# Use the official .NET 9.0 runtime as base image
FROM mcr.microsoft.com/dotnet/runtime:9.0 AS base
WORKDIR /app

# Use the official .NET 9.0 SDK for building
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Copy project files
COPY ["VehicleTireShopDemo/VehicleTireShopDemo.csproj", "VehicleTireShopDemo/"]
COPY ["VehicleAssembly/VehicleAssembly.csproj", "VehicleAssembly/"]
COPY ["TireFittingShop/TireFittingShop.csproj", "TireFittingShop/"]

# Restore dependencies
RUN dotnet restore "VehicleTireShopDemo/VehicleTireShopDemo.csproj"

# Copy all source code
COPY . .

# Build the application
WORKDIR "/src/VehicleTireShopDemo"
RUN dotnet build "VehicleTireShopDemo.csproj" -c Release -o /app/build

# Publish the application
FROM build AS publish
RUN dotnet publish "VehicleTireShopDemo.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final stage
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

# Set the entry point
ENTRYPOINT ["dotnet", "VehicleTireShopDemo.dll"]
