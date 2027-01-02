// <copyright file="CrmQuoteConfigurationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>A quote configuration.</summary>
/// <param name="Id">The id.</param>
/// <param name="OpportunityId">The opportunity.</param>
/// <param name="ProductConfigurationId">The product configuration.</param>
/// <param name="PartnerId">The partner.</param>
/// <param name="Name">The name.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="Currency">The currency.</param>
/// <param name="RuleDiscountPercent">The discount of the pricing rule.</param>
/// <param name="ExtraDiscountPercent">The added discount.</param>
/// <param name="DiscountPercent">The total discount.</param>
/// <param name="NetTotal">The net total.</param>
/// <param name="Status">The status.</param>
/// <param name="RequiredApproverRole">The role that must approve.</param>
/// <param name="DecidedByUserId">The user who decided.</param>
/// <param name="DecidedAt">When the decision was taken.</param>
/// <param name="DecisionReason">The reason of a rejection.</param>
/// <param name="CreatedAt">When the quote was created.</param>
public sealed record CrmQuoteConfigurationDto(
    Guid Id,
    Guid? OpportunityId,
    Guid? ProductConfigurationId,
    Guid? PartnerId,
    string Name,
    decimal Quantity,
    decimal UnitPrice,
    string Currency,
    decimal RuleDiscountPercent,
    decimal ExtraDiscountPercent,
    decimal DiscountPercent,
    decimal NetTotal,
    string Status,
    string? RequiredApproverRole,
    Guid? DecidedByUserId,
    DateTime? DecidedAt,
    string? DecisionReason,
    DateTime? CreatedAt)
{
    /// <summary>Builds the answer of a quote.</summary>
    /// <param name="quote">The quote.</param>
    /// <returns>The answer.</returns>
    public static CrmQuoteConfigurationDto From(CrmQuoteConfiguration quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        return new CrmQuoteConfigurationDto(
            quote.Id,
            quote.OpportunityId,
            quote.ProductConfigurationId,
            quote.PartnerId,
            quote.Name,
            quote.Quantity,
            quote.UnitPrice,
            quote.Currency,
            quote.RuleDiscountPercent,
            quote.ExtraDiscountPercent,
            quote.DiscountPercent,
            quote.NetTotal,
            quote.Status,
            quote.RequiredApproverRole,
            quote.DecidedByUserId,
            quote.DecidedAt,
            quote.DecisionReason,
            quote.CreatedAt);
    }
}
