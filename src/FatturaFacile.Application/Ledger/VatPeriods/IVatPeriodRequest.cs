// <copyright file="IVatPeriodRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.VatPeriods;

/// <summary>
/// A request that names a VAT period: the periodicity, the year and the number of the month, quarter or half.
/// </summary>
public interface IVatPeriodRequest
{
    /// <summary>
    /// Gets the periodicity (monthly, quarterly or semiannual).
    /// </summary>
    public string? PeriodType { get; }

    /// <summary>
    /// Gets the year.
    /// </summary>
    public int? Year { get; }

    /// <summary>
    /// Gets the number of the month, quarter or half.
    /// </summary>
    public int? Period { get; }
}
