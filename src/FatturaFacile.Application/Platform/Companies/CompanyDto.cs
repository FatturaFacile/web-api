// <copyright file="CompanyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Platform.Companies;

/// <summary>
/// A legal entity of the active tenant.
/// </summary>
public record CompanyDto
{
    /// <summary>
    /// Gets the company identifier.
    /// </summary>
    public Guid Id { get; init; }

    /// <summary>
    /// Gets the parent company of a group structure, when any.
    /// </summary>
    public Guid? ParentCompanyId { get; init; }

    /// <summary>
    /// Gets the company code.
    /// </summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>
    /// Gets the registered legal name.
    /// </summary>
    public string LegalName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the legal name under the key the screens read ("name").
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the trade name, when any.
    /// </summary>
    public string? TradeName { get; init; }

    /// <summary>
    /// Gets the VAT number, when known.
    /// </summary>
    public string? VatNumber { get; init; }

    /// <summary>
    /// Gets the tax code, when known.
    /// </summary>
    public string? TaxCode { get; init; }

    /// <summary>
    /// Gets the ISO 3166-1 alpha-2 country.
    /// </summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>
    /// Gets the ISO 4217 currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether the company is active.
    /// </summary>
    public bool IsActive { get; init; }

    /// <summary>
    /// Gets the consolidation method: full, proportional or equity.
    /// </summary>
    public string ConsolidationMethod { get; init; } = string.Empty;

    /// <summary>
    /// Gets the percentage of the company the group owns, with two decimals.
    /// </summary>
    public string OwnershipPercentage { get; init; } = string.Empty;

    /// <summary>
    /// Gets a value indicating whether customers and products are shared with the group.
    /// </summary>
    public bool SharesMasterData { get; init; }

    /// <summary>
    /// Gets the UTC creation instant.
    /// </summary>
    public DateTime? CreatedAt { get; init; }
}
