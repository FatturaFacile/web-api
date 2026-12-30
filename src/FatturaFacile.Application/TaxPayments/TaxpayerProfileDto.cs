// <copyright file="TaxpayerProfileDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The fiscal profile of the company.</summary>
public sealed record TaxpayerProfileDto
{
    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the fiscal code.</summary>
    public string? FiscalCode { get; init; }

    /// <summary>Gets the VAT number.</summary>
    public string? VatNumber { get; init; }

    /// <summary>Gets the taxpayer name.</summary>
    public string? TaxpayerName { get; init; }

    /// <summary>Gets the canton.</summary>
    public string? CantonCode { get; init; }

    /// <summary>Gets the Swiss VAT method.</summary>
    public string SwissVatMethod { get; init; } = string.Empty;

    /// <summary>Gets the Swiss identification number.</summary>
    public string? SwissUid { get; init; }

    /// <summary>Gets the overdue tax roll debt.</summary>
    public decimal OverdueTaxRollsAmount { get; init; }

    /// <summary>Gets the debit IBAN.</summary>
    public string? DebtorIban { get; init; }

    /// <summary>Gets the INPS registration number.</summary>
    public string? InpsMatricola { get; init; }

    /// <summary>Gets the INPS office code.</summary>
    public string? InpsOfficeCode { get; init; }

    /// <summary>Gets the INAIL office code.</summary>
    public string? InailOfficeCode { get; init; }

    /// <summary>Gets the INAIL position.</summary>
    public string? InailPosition { get; init; }
}
