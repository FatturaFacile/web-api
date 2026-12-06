// <copyright file="EvaluatePricingGuardrailCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;

/// <summary>
/// Evaluates a price rule against the margin guardrail ("POST /api/v1/sales-bounded-context/pricing-guardrails").
/// </summary>
public sealed record EvaluatePricingGuardrailCommand : ICommand<SbcPricingGuardrailDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the rule code.
    /// </summary>
    public Optional<string?> RuleCode { get; init; }

    /// <summary>
    /// Gets the name (required).
    /// </summary>
    public Optional<string?> Name { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the customer segment.
    /// </summary>
    public Optional<string?> CustomerSegment { get; init; }

    /// <summary>
    /// Gets the base unit price (required).
    /// </summary>
    public Optional<decimal?> BaseUnitPrice { get; init; }

    /// <summary>
    /// Gets the unit cost (required).
    /// </summary>
    public Optional<decimal?> UnitCost { get; init; }

    /// <summary>
    /// Gets the cascading discounts.
    /// </summary>
    public Optional<IReadOnlyList<decimal>?> CascadingDiscounts { get; init; }

    /// <summary>
    /// Gets the tier breaks.
    /// </summary>
    public Optional<JsonElement?> TierBreaks { get; init; }

    /// <summary>
    /// Gets the promo code.
    /// </summary>
    public Optional<string?> PromoCode { get; init; }

    /// <summary>
    /// Gets the promo discount percentage.
    /// </summary>
    public Optional<decimal?> PromoDiscountPct { get; init; }

    /// <summary>
    /// Gets the min margin percentage.
    /// </summary>
    public Optional<decimal?> MinMarginPct { get; init; }
}
