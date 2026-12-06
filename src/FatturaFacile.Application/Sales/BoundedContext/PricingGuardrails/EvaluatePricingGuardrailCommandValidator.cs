// <copyright file="EvaluatePricingGuardrailCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;

/// <summary>
/// Validates <see cref="EvaluatePricingGuardrailCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class EvaluatePricingGuardrailCommandValidator : AbstractValidator<EvaluatePricingGuardrailCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EvaluatePricingGuardrailCommandValidator"/> class.
    /// </summary>
    public EvaluatePricingGuardrailCommandValidator()
    {
        this.OptionalText(c => c.RuleCode.Value, "rule_code", 40);
        this.RequiredText(c => c.Name.Value, "name", 160);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.OptionalText(c => c.CustomerSegment.Value, "customer_segment", 64);
        this.RequiredNumber(c => c.BaseUnitPrice.Value, "base_unit_price", min: 0m, max: null);
        this.RequiredNumber(c => c.UnitCost.Value, "unit_cost", min: 0m, max: null);
        this.NumberItems(c => c.CascadingDiscounts.Value, "cascading_discounts", min: 0m, max: 100m);
        this.OptionalText(c => c.PromoCode.Value, "promo_code", 40);
        this.OptionalNumber(c => c.PromoDiscountPct.Value, "promo_discount_pct", min: 0m, max: 100m);
        this.OptionalNumber(c => c.MinMarginPct.Value, "min_margin_pct", min: 0m, max: 100m);
    }
}
