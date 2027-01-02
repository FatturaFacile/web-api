// <copyright file="CrmQuoteInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>What the price of a quote is computed from.</summary>
/// <param name="ProductConfigurationId">The product configuration that gives the unit price.</param>
/// <param name="PartnerId">The partner, whose tier selects the reserved rules.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ExtraDiscountPercent">The added discount.</param>
public sealed record CrmQuoteInput(Guid? ProductConfigurationId, Guid? PartnerId, decimal? Quantity, decimal? UnitPrice, string? Currency, decimal? ExtraDiscountPercent)
{
    /// <summary>Gets the input of a stored quote.</summary>
    /// <param name="quote">The quote.</param>
    /// <returns>The input.</returns>
    public static CrmQuoteInput Of(Domain.Crm.CrmQuoteConfiguration quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return new CrmQuoteInput(quote.ProductConfigurationId, quote.PartnerId, quote.Quantity, quote.UnitPrice, quote.Currency, quote.ExtraDiscountPercent);
    }
}
