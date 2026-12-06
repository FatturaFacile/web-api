// <copyright file="ToleranceRuleLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The limits of the values of a tolerance rule.
/// </summary>
public static class ToleranceRuleLimits
{
    /// <summary>
    /// The largest percentage.
    /// </summary>
    public const decimal MaxPercent = 100m;

    /// <summary>
    /// The largest price tolerance amount.
    /// </summary>
    public const decimal MaxPriceAmount = 9_999_999_999_999m;

    /// <summary>
    /// The largest quantity tolerance.
    /// </summary>
    public const decimal MaxQuantityAmount = 9_999_999_999m;

    /// <summary>
    /// The largest priority.
    /// </summary>
    public const int MaxPriority = 65_535;
}
