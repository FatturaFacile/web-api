// <copyright file="SbcPricingGuardrail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

#pragma warning disable RCS1085 // The backing fields are assigned by the domain methods while the properties stay init-only.

/// <summary>
/// A pricing guardrail of the sales bounded context (table "sbc_pricing_guardrails").
/// </summary>
public sealed class SbcPricingGuardrail : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The approval status of a breach that a manager approved.
    /// </summary>
    public const string ApprovalApprovedOverride = "approved_override";

    private string _approvalStatus = string.Empty;
    private string? _approvedByName;
    private string? _breachAuditLog;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the rule code.
    /// </summary>
    public string RuleCode { get; init; } = string.Empty;

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the customer segment.
    /// </summary>
    public string CustomerSegment { get; init; } = string.Empty;

    /// <summary>
    /// Gets the base unit price.
    /// </summary>
    public decimal BaseUnitPrice { get; init; }

    /// <summary>
    /// Gets the unit cost.
    /// </summary>
    public decimal UnitCost { get; init; }

    /// <summary>
    /// Gets the cascading discounts.
    /// </summary>
    public string? CascadingDiscounts { get; init; }

    /// <summary>
    /// Gets the tier breaks.
    /// </summary>
    public string? TierBreaks { get; init; }

    /// <summary>
    /// Gets the promo code.
    /// </summary>
    public string? PromoCode { get; init; }

    /// <summary>
    /// Gets the promo discount percentage.
    /// </summary>
    public decimal PromoDiscountPct { get; init; }

    /// <summary>
    /// Gets the resolved net price.
    /// </summary>
    public decimal ResolvedNetPrice { get; init; }

    /// <summary>
    /// Gets the calculated margin percentage.
    /// </summary>
    public decimal CalculatedMarginPct { get; init; }

    /// <summary>
    /// Gets the min margin percentage.
    /// </summary>
    public decimal MinMarginPct { get; init; }

    /// <summary>
    /// Gets or initializes a value indicating whether the guardrail breached applies.
    /// </summary>
    public bool GuardrailBreached { get; init; }

    /// <summary>
    /// Gets the approval status.
    /// </summary>
    public string ApprovalStatus
    {
        get => _approvalStatus;
        init => _approvalStatus = value;
    }

    /// <summary>
    /// Gets the approved by name.
    /// </summary>
    public string? ApprovedByName
    {
        get => _approvedByName;
        init => _approvedByName = value;
    }

    /// <summary>
    /// Gets the breach audit log.
    /// </summary>
    public string? BreachAuditLog
    {
        get => _breachAuditLog;
        init => _breachAuditLog = value;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the approval of a margin override by a manager.
    /// </summary>
    /// <param name="approvedBy">The name of the approver.</param>
    /// <param name="auditLog">The breach audit log (JSON) including the approval.</param>
    public void ApproveOverride(string approvedBy, string auditLog)
    {
        _approvalStatus = ApprovalApprovedOverride;
        _approvedByName = approvedBy;
        _breachAuditLog = auditLog;
    }
}
