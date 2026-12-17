// <copyright file="OeePeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.ShopControl.Oee;

/// <summary>Reads the instants of a query string.</summary>
public static class OeePeriod
{
    /// <summary>Parses an instant; without an offset it is UTC.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The instant, or <see langword="null"/> when it is not one.</returns>
    public static DateTimeOffset? Parse(string? value) =>
        DateTimeOffset.TryParse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var parsed) ? parsed : null;
}
