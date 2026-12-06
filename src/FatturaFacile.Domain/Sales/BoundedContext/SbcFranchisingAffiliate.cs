// <copyright file="SbcFranchisingAffiliate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// A franchising affiliate of the sales bounded context (table "sbc_franchising_affiliates").
/// </summary>
public sealed class SbcFranchisingAffiliate : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the affiliate code.
    /// </summary>
    public string AffiliateCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the franchisor brand.
    /// </summary>
    public string FranchisorBrand { get; init; } = string.Empty;

    /// <summary>
    /// Gets the store name.
    /// </summary>
    public string StoreName { get; init; } = string.Empty;

    /// <summary>
    /// Gets the country.
    /// </summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the sell out turnover.
    /// </summary>
    public decimal SellOutTurnover { get; init; }

    /// <summary>
    /// Gets the royalty rate percentage.
    /// </summary>
    public decimal RoyaltyRatePct { get; init; }

    /// <summary>
    /// Gets the marketing fund rate percentage.
    /// </summary>
    public decimal MarketingFundRatePct { get; init; }

    /// <summary>
    /// Gets the calculated royalty amount.
    /// </summary>
    public decimal CalculatedRoyaltyAmount { get; init; }

    /// <summary>
    /// Gets the calculated marketing fund amount.
    /// </summary>
    public decimal CalculatedMarketingFundAmount { get; init; }

    /// <summary>
    /// Gets the total fee invoiceable.
    /// </summary>
    public decimal TotalFeeInvoiceable { get; init; }

    /// <summary>
    /// Gets the pushed price list version.
    /// </summary>
    public string PushedPriceListVersion { get; init; } = string.Empty;

    /// <summary>
    /// Gets the network avg turnover.
    /// </summary>
    public decimal NetworkAvgTurnover { get; init; }

    /// <summary>
    /// Gets the benchmark index percentage.
    /// </summary>
    public decimal BenchmarkIndexPct { get; init; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
