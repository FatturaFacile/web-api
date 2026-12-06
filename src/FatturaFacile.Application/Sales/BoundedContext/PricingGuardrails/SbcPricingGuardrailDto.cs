// <copyright file="SbcPricingGuardrailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.PricingGuardrails;

/// <summary>
/// A pricing guardrail, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="RuleCode">The rule code.</param>
/// <param name="Name">The name.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CustomerSegment">The customer segment.</param>
/// <param name="BaseUnitPrice">The base unit price.</param>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="CascadingDiscounts">The cascading discounts.</param>
/// <param name="TierBreaks">The tier breaks.</param>
/// <param name="PromoCode">The promo code.</param>
/// <param name="PromoDiscountPct">The promo discount percentage.</param>
/// <param name="ResolvedNetPrice">The resolved net price.</param>
/// <param name="CalculatedMarginPct">The calculated margin percentage.</param>
/// <param name="MinMarginPct">The min margin percentage.</param>
/// <param name="GuardrailBreached">The guardrail breached.</param>
/// <param name="ApprovalStatus">The approval status.</param>
/// <param name="ApprovedByName">The approved by name.</param>
/// <param name="BreachAuditLog">The breach audit log.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcPricingGuardrailDto(
    Guid Id,
    Guid? TenantId,
    string RuleCode,
    string Name,
    string Currency,
    string CustomerSegment,
    [property: FixedScaleDecimal(4)] decimal BaseUnitPrice,
    [property: FixedScaleDecimal(4)] decimal UnitCost,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? CascadingDiscounts,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? TierBreaks,
    string? PromoCode,
    [property: FixedScaleDecimal(2)] decimal PromoDiscountPct,
    [property: FixedScaleDecimal(4)] decimal ResolvedNetPrice,
    [property: FixedScaleDecimal(2)] decimal CalculatedMarginPct,
    [property: FixedScaleDecimal(2)] decimal MinMarginPct,
    bool GuardrailBreached,
    string ApprovalStatus,
    string? ApprovedByName,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? BreachAuditLog,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
