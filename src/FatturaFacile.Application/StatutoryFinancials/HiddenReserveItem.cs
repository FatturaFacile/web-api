// <copyright file="HiddenReserveItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>An asset with a hidden reserve.</summary>
public sealed record HiddenReserveItem
{
    /// <summary>Gets the label.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets the book value.</summary>
    public decimal BookValue { get; init; }

    /// <summary>Gets the true and fair value.</summary>
    public decimal FerValue { get; init; }
}
