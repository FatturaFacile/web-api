// <copyright file="ManualItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>A manual forecast item; the amount is a decimal string (Laravel "ManualItemResource").</summary>
public sealed record ManualItemDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the label.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the reliability tier.</summary>
    public string Tier { get; init; } = string.Empty;

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the direction, inflow or outflow.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the amount.</summary>
    public string Amount { get; init; } = "0.00";

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the date of the first occurrence.</summary>
    public DateOnly FirstDate { get; init; }

    /// <summary>Gets how often it repeats.</summary>
    public string Frequency { get; init; } = string.Empty;

    /// <summary>Gets the last day it can occur.</summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>Gets a value indicating whether the item enters the projection.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
