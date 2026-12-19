// <copyright file="TravelVehicleTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Travel;

/// <summary>The vehicle types of a mileage rate.</summary>
public static class TravelVehicleTypes
{
    /// <summary>A car.</summary>
    public const string Car = "car";

    /// <summary>A motorcycle.</summary>
    public const string Motorcycle = "motorcycle";

    /// <summary>A bicycle.</summary>
    public const string Bicycle = "bicycle";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Car, Motorcycle, Bicycle];
}
