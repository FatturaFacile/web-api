// <copyright file="ArubaTier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ArubaEInvoicing;

/// <summary>A plan of the Aruba service, with the number of files it allows.</summary>
/// <param name="HourlyLimit">The files per hour.</param>
/// <param name="AnnualLimit">The files per year.</param>
public sealed record ArubaTier(int HourlyLimit, int AnnualLimit)
{
    /// <summary>Gets the plans, indexed by tier.</summary>
    public static IReadOnlyList<ArubaTier> All { get; } = [new(60, 10_000), new(120, 50_000), new(300, 250_000)];
}
