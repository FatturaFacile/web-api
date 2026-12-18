// <copyright file="RpLocalHolidayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>A recorded local holiday.</summary>
public sealed record RpLocalHolidayDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the canton or province.</summary>
    public string? RegionCode { get; init; }

    /// <summary>Gets the municipality.</summary>
    public string? Municipality { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the day of the month.</summary>
    public int Day { get; init; }

    /// <summary>Gets the year; null when it repeats.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the fraction of the day off.</summary>
    public decimal DayFraction { get; init; }

    /// <summary>Gets a value indicating whether it is a generic default.</summary>
    public bool IsGeneric { get; init; }
}
