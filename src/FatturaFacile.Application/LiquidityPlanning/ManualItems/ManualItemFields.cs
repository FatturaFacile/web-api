// <copyright file="ManualItemFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.ManualItems;

/// <summary>The fields shared by the creation and the change of a manual forecast item (Laravel "ManualItemRequest").</summary>
public abstract record ManualItemFields
{
    /// <summary>Gets the label (up to 150 characters).</summary>
    public Optional<string?> Label { get; init; }

    /// <summary>Gets the reliability tier: certain, probable or estimated.</summary>
    public Optional<string?> Tier { get; init; }

    /// <summary>Gets the category.</summary>
    public Optional<string?> Category { get; init; }

    /// <summary>Gets the direction: inflow or outflow.</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets the amount, above zero.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the ISO 4217 currency (three letters).</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the date of the first occurrence.</summary>
    public Optional<DateOnly?> FirstDate { get; init; }

    /// <summary>Gets how often it repeats.</summary>
    public Optional<string?> Frequency { get; init; }

    /// <summary>Gets the last day it can occur.</summary>
    public Optional<DateOnly?> EndDate { get; init; }

    /// <summary>Gets a value indicating whether the item enters the projection; active when left out.</summary>
    public Optional<bool?> IsActive { get; init; }

    /// <summary>Gets the notes (up to 2000 characters).</summary>
    public Optional<string?> Notes { get; init; }
}
