// <copyright file="EvaluatePricingGuardrailBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;

/// <summary>
/// Builds a pricing guardrail evaluation (Laravel "EvaluatePricingAndMarginGuardrailHandler"): applies the cascading and promotion
/// discounts to the base price, computes the margin over the unit cost and flags a breach of the minimum margin, which then waits
/// for the approval of a manager.
/// </summary>
/// <param name="clock">The clock.</param>
public sealed class EvaluatePricingGuardrailBuilder(IDateTimeProvider clock)
    : ISbcRecordBuilder<EvaluatePricingGuardrailCommand, SbcPricingGuardrail>
{
    /// <summary>
    /// The approval status of a price within the margin guardrail.
    /// </summary>
    public const string AutoApproved = "auto_approved";

    /// <summary>
    /// The approval status of a price that breaches the margin guardrail.
    /// </summary>
    public const string PendingManagerApproval = "pending_manager_approval";

    private const decimal DefaultBasePrice = 100m;
    private const decimal DefaultUnitCost = 65m;
    private const decimal DefaultMinimumMargin = 15m;

    /// <inheritdoc/>
    public Task<SbcPricingGuardrail> BuildAsync(EvaluatePricingGuardrailCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var basePrice = SbcMoney.Normalize(command.BaseUnitPrice.Value ?? DefaultBasePrice);
        var unitCost = SbcMoney.Normalize(command.UnitCost.Value ?? DefaultUnitCost);
        var cascading = command.CascadingDiscounts.Value ?? [];
        var promotion = command.PromoDiscountPct.Value ?? 0m;
        List<decimal> discounts = [.. cascading];
        if (promotion > 0m)
        {
            discounts.Add(promotion);
        }

        var resolved = SbcMoney.ApplyCascadingDiscounts(basePrice, discounts);
        var margin = SbcMoney.MarginPercentage(resolved, unitCost);
        var minimum = command.MinMarginPct.Value ?? DefaultMinimumMargin;
        var breached = margin < minimum;
        var guardrail = new SbcPricingGuardrail
        {
            RuleCode = command.RuleCode.Value ?? SbcCodes.Next("PRC-", 6),
            Name = command.Name.Value!,
            Currency = (command.Currency.Value ?? "CHF").ToUpperInvariant(),
            CustomerSegment = command.CustomerSegment.Value ?? "enterprise",
            BaseUnitPrice = basePrice,
            UnitCost = unitCost,
            CascadingDiscounts = SbcJson.ArrayOf(cascading.Select(d => (JsonNode?)JsonValue.Create(d))).ToJsonString(),
            TierBreaks = SbcJson.Raw(command.TierBreaks.Value) ?? "[]",
            PromoCode = command.PromoCode.Value,
            PromoDiscountPct = SbcMoney.Round(promotion, 2),
            ResolvedNetPrice = resolved,
            CalculatedMarginPct = margin,
            MinMarginPct = SbcMoney.Round(minimum, 2),
            GuardrailBreached = breached,
            ApprovalStatus = breached ? PendingManagerApproval : AutoApproved,
            BreachAuditLog = breached ? SbcJson.ArrayOf([BreachEntry(margin, minimum)]).ToJsonString() : "[]",
        };
        return Task.FromResult(guardrail);
    }

    private JsonObject BreachEntry(decimal margin, decimal minimum) => new()
    {
        ["action"] = "guardrail_breached",
        ["actual_margin_pct"] = margin,
        ["min_margin_pct"] = minimum,
        ["at"] = SbcJson.Stamp(clock.UtcNow),
    };
}
