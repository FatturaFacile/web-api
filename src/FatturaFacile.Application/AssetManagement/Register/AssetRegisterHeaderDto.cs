// <copyright file="AssetRegisterHeaderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>The statutory heading of the register.</summary>
public sealed record AssetRegisterHeaderDto
{
    /// <summary>Gets the company name.</summary>
    public string CompanyName { get; init; } = string.Empty;

    /// <summary>Gets the legal name.</summary>
    public string LegalName { get; init; } = string.Empty;

    /// <summary>Gets the tax identifier.</summary>
    public string TaxId { get; init; } = string.Empty;

    /// <summary>Gets the fiscal code.</summary>
    public string FiscalCode { get; init; } = string.Empty;

    /// <summary>Gets the jurisdiction: CH or IT.</summary>
    public string Jurisdiction { get; init; } = "IT";

    /// <summary>Gets the legal reference.</summary>
    public string LegalReference { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the ledger.</summary>
    public string LedgerType { get; init; } = string.Empty;

    /// <summary>Gets when the register was produced.</summary>
    public DateTime GeneratedAt { get; init; }
}
