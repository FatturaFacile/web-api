// <copyright file="TravelRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;

namespace FatturaFacile.Application.Travel;

/// <summary>The shared validation and normalisation rules of the travel expense module.</summary>
public static class TravelRules
{
    /// <summary>The first accepted year of a rate table.</summary>
    public const int MinYear = 2000;

    /// <summary>The last accepted year of a rate table.</summary>
    public const int MaxYear = 2100;

    /// <summary>The largest accepted money amount.</summary>
    public const decimal MaxMoney = 999_999_999_999m;

    /// <summary>Gets the currencies of the module.</summary>
    public static IReadOnlyList<string> Currencies { get; } = ["EUR", "CHF"];

    /// <summary>Rounds a money amount to two decimals.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Rounds a percentage or a rate to four decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Rate(decimal value) => Math.Round(value, 4, MidpointRounding.AwayFromZero);

    /// <summary>The reimbursement of a journey: the kilometres (doubled for a round trip) times the rate, rounded half up to the cent.</summary>
    /// <param name="distanceKm">The one-way distance in kilometres.</param>
    /// <param name="ratePerKm">The reimbursement per kilometre.</param>
    /// <param name="roundTrip">True when the distance is travelled twice.</param>
    /// <returns>The amount.</returns>
    public static decimal MileageAmount(decimal distanceKm, decimal ratePerKm, bool roundTrip) =>
        Money((roundTrip ? distanceKm * 2m : distanceKm) * ratePerKm);

    /// <summary>Tells whether a text is a two-letter country code.</summary>
    /// <param name="value">The text.</param>
    /// <returns>True for two ASCII letters.</returns>
    public static bool IsCountryCode(string value) => value is { Length: 2 } && value.All(char.IsAsciiLetter);

    /// <summary>Tells whether a text is a time of day written HH:mm.</summary>
    /// <param name="value">The text.</param>
    /// <returns>True for a valid time.</returns>
    public static bool IsTime(string value) =>
        value is { Length: 5 } && value[2] == ':' && TimeOnly.TryParseExact(value, "HH:mm", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _);

    /// <summary>Tells whether a text names a jurisdiction.</summary>
    /// <param name="value">The text.</param>
    /// <returns>True for IT or CH.</returns>
    public static bool IsJurisdiction(string value) => TravelJurisdictions.All.Contains(value, StringComparer.Ordinal);
}
