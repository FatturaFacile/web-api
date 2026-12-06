// <copyright file="SbcPricingGuardrailListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;

/// <summary>
/// Listing rules of the pricing guardrail records: the grid columns and the order.
/// </summary>
public sealed class SbcPricingGuardrailListing : ISbcListing<SbcPricingGuardrail>
{
    /// <summary>
    /// Gets the grid columns.
    /// </summary>
    public static GridColumnMap<SbcPricingGuardrail> Columns { get; } = new GridColumnMap<SbcPricingGuardrail>()
        .Add("id", e => e.Id)
        .Add("rule_code", e => e.RuleCode)
        .Add("name", e => e.Name)
        .Add("currency", e => e.Currency)
        .Add("customer_segment", e => e.CustomerSegment)
        .Add("base_unit_price", e => e.BaseUnitPrice)
        .Add("unit_cost", e => e.UnitCost)
        .Add("promo_code", e => e.PromoCode)
        .Add("promo_discount_pct", e => e.PromoDiscountPct)
        .Add("resolved_net_price", e => e.ResolvedNetPrice)
        .Add("calculated_margin_pct", e => e.CalculatedMarginPct)
        .Add("min_margin_pct", e => e.MinMarginPct)
        .Add("guardrail_breached", e => e.GuardrailBreached)
        .Add("approval_status", e => e.ApprovalStatus)
        .Add("approved_by_name", e => e.ApprovedByName)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public static IOrderedQueryable<SbcPricingGuardrail> Order(IQueryable<SbcPricingGuardrail> query) =>
        query.OrderByDescending(e => e.CreatedAt).ThenBy(e => e.Id);
}
