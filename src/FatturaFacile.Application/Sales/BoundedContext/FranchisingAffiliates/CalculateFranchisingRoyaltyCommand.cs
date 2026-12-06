// <copyright file="CalculateFranchisingRoyaltyCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.FranchisingAffiliates;

/// <summary>
/// Calculates the royalties of a franchising affiliate ("POST /api/v1/sales-bounded-context/franchising-affiliates").
/// </summary>
public sealed record CalculateFranchisingRoyaltyCommand : ICommand<SbcFranchisingAffiliateDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the affiliate code.
    /// </summary>
    public Optional<string?> AffiliateCode { get; init; }

    /// <summary>
    /// Gets the franchisor brand.
    /// </summary>
    public Optional<string?> FranchisorBrand { get; init; }

    /// <summary>
    /// Gets the store name (required).
    /// </summary>
    public Optional<string?> StoreName { get; init; }

    /// <summary>
    /// Gets the country.
    /// </summary>
    public Optional<string?> Country { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the sell out turnover (required).
    /// </summary>
    public Optional<decimal?> SellOutTurnover { get; init; }

    /// <summary>
    /// Gets the royalty rate percentage.
    /// </summary>
    public Optional<decimal?> RoyaltyRatePct { get; init; }

    /// <summary>
    /// Gets the marketing fund rate percentage.
    /// </summary>
    public Optional<decimal?> MarketingFundRatePct { get; init; }

    /// <summary>
    /// Gets the pushed price list version.
    /// </summary>
    public Optional<string?> PushedPriceListVersion { get; init; }

    /// <summary>
    /// Gets the network avg turnover.
    /// </summary>
    public Optional<decimal?> NetworkAvgTurnover { get; init; }
}
