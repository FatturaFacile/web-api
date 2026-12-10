// <copyright file="CpqConversionTargets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Quoting;

/// <summary>
/// What an accepted proposal converts into automatically (Laravel "ConversionTarget").
/// </summary>
public static class CpqConversionTargets
{
    /// <summary>A sales order.</summary>
    public const string SalesOrder = "sales_order";

    /// <summary>A sales invoice.</summary>
    public const string Invoice = "invoice";

    /// <summary>Gets every target.</summary>
    public static IReadOnlyList<string> All { get; } = [SalesOrder, Invoice];

    /// <summary>
    /// Determines whether a target is known.
    /// </summary>
    /// <param name="target">The target.</param>
    /// <returns><see langword="true"/> when known.</returns>
    public static bool IsValid(string? target) => target is not null && All.Contains(target, StringComparer.Ordinal);
}
