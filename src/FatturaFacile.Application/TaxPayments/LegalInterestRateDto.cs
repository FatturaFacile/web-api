// <copyright file="LegalInterestRateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A statutory legal interest rate.</summary>
public sealed record LegalInterestRateDto
{
    /// <summary>Gets the first day of validity.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public DateOnly? ValidTo { get; init; }

    /// <summary>Gets the annual rate in percent.</summary>
    public decimal AnnualPercent { get; init; }

    /// <summary>Gets the decree.</summary>
    public string LegalReference { get; init; } = string.Empty;
}
