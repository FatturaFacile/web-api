// <copyright file="EvaluatePricingGuardrailPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/pricing-guardrails" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class EvaluatePricingGuardrailPayload
{
    private readonly JsonFieldReader _reader;
    private readonly EvaluatePricingGuardrailCommand _command;

    private EvaluatePricingGuardrailPayload(JsonFieldReader reader, EvaluatePricingGuardrailCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static EvaluatePricingGuardrailPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new EvaluatePricingGuardrailCommand
        {
            RuleCode = reader.ReadString(body, "rule_code"),
            Name = reader.ReadString(body, "name"),
            Currency = reader.ReadString(body, "currency"),
            CustomerSegment = reader.ReadString(body, "customer_segment"),
            BaseUnitPrice = reader.ReadDecimal(body, "base_unit_price"),
            UnitCost = reader.ReadDecimal(body, "unit_cost"),
            CascadingDiscounts = reader.ReadDecimalList(body, "cascading_discounts"),
            TierBreaks = reader.ReadStructure(body, "tier_breaks"),
            PromoCode = reader.ReadString(body, "promo_code"),
            PromoDiscountPct = reader.ReadDecimal(body, "promo_discount_pct"),
            MinMarginPct = reader.ReadDecimal(body, "min_margin_pct"),
        };
        return new EvaluatePricingGuardrailPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<EvaluatePricingGuardrailCommand> EnsureTypesAsync(IValidator<EvaluatePricingGuardrailCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
