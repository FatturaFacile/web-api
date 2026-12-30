// <copyright file="RunPreviewHeaderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The period and totals of a simulation.</summary>
public sealed record RunPreviewHeaderDto
{
    /// <summary>Gets the first day.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the period kind.</summary>
    public string PeriodKind { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the exchange rate.</summary>
    public decimal ExchangeRate { get; init; }

    /// <summary>Gets the collected costs.</summary>
    public string TotalRawCosts { get; init; } = string.Empty;

    /// <summary>Gets the excluded shareholder costs.</summary>
    public string ExcludedShareholderCosts { get; init; } = string.Empty;

    /// <summary>Gets the costs without mark-up.</summary>
    public string PassthroughCosts { get; init; } = string.Empty;

    /// <summary>Gets the base of the mark-up.</summary>
    public string EligibleCostBase { get; init; } = string.Empty;

    /// <summary>Gets the mark-up.</summary>
    public string AppliedMarkupAmount { get; init; } = string.Empty;

    /// <summary>Gets the amount to invoice.</summary>
    public string TotalRechargeAmount { get; init; } = string.Empty;
}
