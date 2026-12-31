// <copyright file="CreateCompanyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Companies;

/// <summary>
/// Creates a company in the active tenant.
/// </summary>
public sealed record CreateCompanyCommand : ICommand<CompanyDto>, ITransactionalRequest, IIdempotentRequest
{
    /// <summary>
    /// Gets the company code, unique within the tenant (letters, digits, "-" and "_").
    /// </summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>
    /// Gets the registered legal name.
    /// </summary>
    public string LegalName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the trade name.
    /// </summary>
    public string? TradeName { get; init; }

    /// <summary>
    /// Gets the VAT number.
    /// </summary>
    public string? VatNumber { get; init; }

    /// <summary>
    /// Gets the tax code.
    /// </summary>
    public string? TaxCode { get; init; }

    /// <summary>
    /// Gets the ISO 3166-1 alpha-2 country.
    /// </summary>
    public string Country { get; init; } = "IT";

    /// <summary>
    /// Gets the ISO 4217 currency.
    /// </summary>
    public string Currency { get; init; } = "EUR";

    /// <summary>
    /// Gets the parent company, when the company belongs to a group.
    /// </summary>
    public Guid? ParentCompanyId { get; init; }

    /// <summary>
    /// Gets the consolidation method: full (default), proportional or equity.
    /// </summary>
    public string? ConsolidationMethod { get; init; }

    /// <summary>
    /// Gets the percentage of the company the group owns, 100 by default.
    /// </summary>
    public decimal? OwnershipPercentage { get; init; }

    /// <summary>
    /// Gets a value indicating whether customers and products are shared with the group.
    /// </summary>
    public bool? SharesMasterData { get; init; }

    /// <summary>
    /// Gets a value indicating whether only tenant owners and administrators may create the company (set by the
    /// corporate group routes, never by the client).
    /// </summary>
    [JsonIgnore]
    public bool AdministratorsOnly { get; init; }

    /// <inheritdoc/>
    [JsonIgnore]
    public string? IdempotencyKey { get; init; }
}
