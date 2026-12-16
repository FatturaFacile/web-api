// <copyright file="SafeHarbourVerdictDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>The outcome of the safe harbour validation of one rate.</summary>
public sealed record SafeHarbourVerdictDto
{
    /// <summary>Gets the verdict.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the rate that was applied, in percent.</summary>
    public decimal AppliedRate { get; init; }

    /// <summary>Gets the safe harbour rate, in percent.</summary>
    public decimal? ReferenceRate { get; init; }

    /// <summary>Gets the applied rate against the limit, in percentage points.</summary>
    public decimal? Delta { get; init; }

    /// <summary>Gets the base of the hidden distribution.</summary>
    public decimal HiddenDistributionBase { get; init; }

    /// <summary>Gets the withholding tax rate, in percent.</summary>
    public decimal WithholdingTaxRate { get; init; }

    /// <summary>Gets the withholding tax on the base.</summary>
    public decimal WithholdingTaxAmount { get; init; }

    /// <summary>Gets the withholding tax when the company bears it.</summary>
    public decimal WithholdingTaxGrossedUp { get; init; }

    /// <summary>Gets the code of the explanation.</summary>
    public string MessageCode { get; init; } = string.Empty;

    /// <summary>Gets the circular the safe harbour rate comes from.</summary>
    public string? CircularReference { get; init; }
}
