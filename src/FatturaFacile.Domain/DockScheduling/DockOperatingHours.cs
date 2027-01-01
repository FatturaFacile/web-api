// <copyright file="DockOperatingHours.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DockScheduling;

/// <summary>The weekly opening hours of a dock: key "1" (Monday) to "7" (Sunday), null for a closed day.</summary>
/// <param name="Weekly">The weekly.</param>
/// <param name="BufferMinutes">The buffer minutes.</param>
public sealed record DockOperatingHours(IReadOnlyDictionary<string, DockDayHours?> Weekly, int? BufferMinutes)
{
    /// <summary>Gets the default.</summary>
    public static DockOperatingHours Default { get; } = new(
        Enumerable.Range(1, 7).ToDictionary(
            d => d.ToString(System.Globalization.CultureInfo.InvariantCulture),
            d => d <= 5 ? new DockDayHours("07:00", "18:00", [new DockBreak("12:00", "13:00")]) : null,
            StringComparer.Ordinal),
        5);
}
