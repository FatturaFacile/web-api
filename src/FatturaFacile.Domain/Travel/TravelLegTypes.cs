// <copyright file="TravelLegTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Travel;

/// <summary>The kinds of leg of a trip itinerary.</summary>
public static class TravelLegTypes
{
    /// <summary>A flight.</summary>
    public const string Flight = "flight";

    /// <summary>A train journey.</summary>
    public const string Train = "train";

    /// <summary>A car transfer.</summary>
    public const string Car = "car";

    /// <summary>A hotel stay (departure and arrival are the check-in and the check-out).</summary>
    public const string Hotel = "hotel";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [Flight, Train, Car, Hotel];
}
