// <copyright file="ThreeWayMatchLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The result of a three-way match of an invoice against an order and a goods receipt (table "three_way_match_logs").
/// </summary>
/// <param name="purchaseOrderId">The purchase order.</param>
/// <param name="purchaseReceiptId">The goods receipt.</param>
/// <param name="passiveInvoiceId">The supplier invoice.</param>
/// <param name="evaluatedAt">When the match ran.</param>
public sealed class ThreeWayMatchLog(Guid purchaseOrderId, Guid purchaseReceiptId, Guid passiveInvoiceId, DateTime evaluatedAt)
    : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the override reason.
    /// </summary>
    public const int ReasonMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the purchase order.
    /// </summary>
    public Guid PurchaseOrderId { get; } = purchaseOrderId;

    /// <summary>
    /// Gets the goods receipt.
    /// </summary>
    public Guid PurchaseReceiptId { get; } = purchaseReceiptId;

    /// <summary>
    /// Gets the supplier invoice.
    /// </summary>
    public Guid PassiveInvoiceId { get; } = passiveInvoiceId;

    /// <summary>
    /// Gets the status (see <see cref="ThreeWayMatchStatuses"/>).
    /// </summary>
    public string MatchStatus { get; private set; } = ThreeWayMatchStatuses.Matched;

    /// <summary>
    /// Gets the net value of the order.
    /// </summary>
    public decimal PoTotalAmount { get; private set; }

    /// <summary>
    /// Gets the value of the goods received, at the order price.
    /// </summary>
    public decimal GrnTotalAmount { get; private set; }

    /// <summary>
    /// Gets the net amount of the invoice.
    /// </summary>
    public decimal InvoiceTotalAmount { get; private set; }

    /// <summary>
    /// Gets the variance between the invoice and the value to invoice.
    /// </summary>
    public decimal VarianceAmount { get; private set; }

    /// <summary>
    /// Gets the variance in percent.
    /// </summary>
    public decimal VariancePercentage { get; private set; }

    /// <summary>
    /// Gets the discrepancy details as a JSON array.
    /// </summary>
    public string DiscrepancyDetails { get; private set; } = "[]";

    /// <summary>
    /// Gets when the match ran.
    /// </summary>
    public DateTime EvaluatedAt { get; } = evaluatedAt;

    /// <summary>
    /// Gets who approved the match or its variance.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets the price tolerance in percent the match used.
    /// </summary>
    public decimal? TolerancePercent { get; private set; }

    /// <summary>
    /// Gets the price tolerance amount the match used.
    /// </summary>
    public decimal? ToleranceAmount { get; private set; }

    /// <summary>
    /// Gets when the variance was approved.
    /// </summary>
    public DateTime? OverrideAt { get; private set; }

    /// <summary>
    /// Gets why the variance was approved.
    /// </summary>
    public string? OverrideReason { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Stores the outcome of the match.
    /// </summary>
    /// <param name="status">The status (see <see cref="ThreeWayMatchStatuses"/>).</param>
    /// <param name="amounts">The ordered, received and invoiced values and the variance.</param>
    /// <param name="tolerance">The tolerance percent and amount used.</param>
    /// <param name="discrepancyDetails">The discrepancy details as a JSON array.</param>
    /// <param name="approvedBy">Who approved a matching invoice.</param>
    public void Record(string status, (decimal Ordered, decimal Received, decimal Invoiced, decimal Variance, decimal VariancePercent) amounts, (decimal Percent, decimal Amount) tolerance, string discrepancyDetails, Guid? approvedBy)
    {
        MatchStatus = CatalogText.Required(status, 50, nameof(status));
        PoTotalAmount = amounts.Ordered;
        GrnTotalAmount = amounts.Received;
        InvoiceTotalAmount = amounts.Invoiced;
        VarianceAmount = amounts.Variance;
        VariancePercentage = amounts.VariancePercent;
        TolerancePercent = tolerance.Percent;
        ToleranceAmount = tolerance.Amount;
        DiscrepancyDetails = discrepancyDetails;
        ApprovedBy = approvedBy;
    }

    /// <summary>
    /// Approves the variance: the invoice is released for payment.
    /// </summary>
    /// <param name="approver">Who approves.</param>
    /// <param name="reason">Why the variance is accepted.</param>
    /// <param name="at">When.</param>
    public void ApproveVariance(Guid? approver, string reason, DateTime at)
    {
        MatchStatus = ThreeWayMatchStatuses.OverrideApproved;
        ApprovedBy = approver;
        OverrideAt = at;
        OverrideReason = CatalogText.Required(reason, ReasonMaxLength, nameof(reason));
    }

    /// <summary>
    /// Records that the variance was handed to a workflow.
    /// </summary>
    public void Escalate() => MatchStatus = ThreeWayMatchStatuses.EscalatedToWorkflow;

    /// <summary>
    /// Records that the approvers refused the variance: the invoice stays blocked.
    /// </summary>
    /// <param name="approver">Who refused.</param>
    /// <param name="at">When.</param>
    public void RejectVariance(Guid? approver, DateTime at)
    {
        MatchStatus = ThreeWayMatchStatuses.Rejected;
        ApprovedBy = approver;
        OverrideAt = at;
    }
}
