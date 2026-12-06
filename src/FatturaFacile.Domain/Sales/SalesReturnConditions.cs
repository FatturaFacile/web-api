// <copyright file="SalesReturnConditions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The conditions of the goods of a sales return line.
/// </summary>
public static class SalesReturnConditions
{
    /// <summary>
    /// The goods can be sold again.
    /// </summary>
    public const string Resellable = "resellable";

    /// <summary>
    /// The goods are damaged and never go back into stock.
    /// </summary>
    public const string Damaged = "damaged";

    /// <summary>
    /// Gets every valid condition.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Resellable, Damaged];

    /// <summary>
    /// Determines whether a value is a condition.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is a valid condition.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);
}
