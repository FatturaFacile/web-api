// <copyright file="WhatIfDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The overrides of a what-if liquidity simulation.</summary>
public sealed record WhatIfDto
{
    /// <summary>Gets the days added to the expected collection of every receivable.</summary>
    public int GlobalCustomerDelayShiftDays { get; init; }

    /// <summary>Gets the percent change of the receipts.</summary>
    public decimal RevenueGrowthPercentage { get; init; }

    /// <summary>Gets the days added to the payment of every supplier bill.</summary>
    public int SupplierPaymentExtensionDays { get; init; }

    /// <summary>Gets the extra annual interest rate, in points, charged on a negative balance.</summary>
    public decimal InterestRateDelta { get; init; }

    /// <summary>Tells whether nothing is overridden.</summary>
    /// <returns><see langword="true"/> when every value is zero.</returns>
    public bool IsNeutral() =>
        GlobalCustomerDelayShiftDays == 0 && RevenueGrowthPercentage == 0m && SupplierPaymentExtensionDays == 0 && InterestRateDelta == 0m;
}
