// <copyright file="InvoiceMatchingRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// One evaluation of a supplier invoice against its purchase order and goods receipts (table "invoice_matching_runs"). The
/// latest run of an invoice is the current one.
/// </summary>
/// <param name="passiveInvoiceId">The supplier invoice.</param>
/// <param name="matchType">The kind of matching (see <see cref="InvoiceMatchTypes"/>).</param>
/// <param name="status">The outcome (see <see cref="InvoiceMatchStatuses"/>).</param>
/// <param name="evaluatedAt">When the invoice was evaluated.</param>
public sealed class InvoiceMatchingRun(Guid passiveInvoiceId, string matchType, string status, DateTime evaluatedAt)
    : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The maximum length of the short text columns.
    /// </summary>
    public const int ShortTextMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the supplier invoice.
    /// </summary>
    public Guid PassiveInvoiceId { get; } = passiveInvoiceId;

    /// <summary>
    /// Gets the purchase order the invoice was matched with.
    /// </summary>
    public Guid? PurchaseOrderId { get; private set; }

    /// <summary>
    /// Gets the supplier of the invoice.
    /// </summary>
    public Guid? SupplierId { get; private set; }

    /// <summary>
    /// Gets the kind of matching (see <see cref="InvoiceMatchTypes"/>).
    /// </summary>
    public string MatchType { get; } = CatalogText.Required(matchType, 10, nameof(matchType));

    /// <summary>
    /// Gets the outcome (see <see cref="InvoiceMatchStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = CatalogText.Required(status, 30, nameof(status));

    /// <summary>
    /// Gets what started the run (see <see cref="MatchTriggers"/>).
    /// </summary>
    public string Trigger { get; private set; } = MatchTriggers.Manual;

    /// <summary>
    /// Gets where the purchase order reference came from ("explicit", "linked", "xml", "ebill", "ocr", "fallback" or "none").
    /// </summary>
    public string ReferenceSource { get; private set; } = "none";

    /// <summary>
    /// Gets the purchase order reference.
    /// </summary>
    public string? ReferenceValue { get; private set; }

    /// <summary>
    /// Gets the currency of the invoice.
    /// </summary>
    public string? Currency { get; private set; }

    /// <summary>
    /// Gets the value of the order lines the invoice touched.
    /// </summary>
    public decimal OrderedTotal { get; private set; }

    /// <summary>
    /// Gets the value of the goods received on them.
    /// </summary>
    public decimal ReceivedTotal { get; private set; }

    /// <summary>
    /// Gets the net total of the invoice.
    /// </summary>
    public decimal InvoicedTotal { get; private set; }

    /// <summary>
    /// Gets the variance between the invoice and the order.
    /// </summary>
    public decimal VarianceAmount { get; private set; }

    /// <summary>
    /// Gets the variance as a percentage.
    /// </summary>
    public decimal VariancePercent { get; private set; }

    /// <summary>
    /// Gets the accrual the invoice clears.
    /// </summary>
    public decimal GrIrAmount { get; private set; }

    /// <summary>
    /// Gets the part of the invoice that is not an accrual.
    /// </summary>
    public decimal PriceVarianceAmount { get; private set; }

    /// <summary>
    /// Gets the number of lines compared.
    /// </summary>
    public int LineCount { get; private set; }

    /// <summary>
    /// Gets the number of discrepant lines.
    /// </summary>
    public int DiscrepancyCount { get; private set; }

    /// <summary>
    /// Gets a value indicating whether this is the latest run of the invoice.
    /// </summary>
    public bool IsCurrent { get; private set; } = true;

    /// <summary>
    /// Gets the discrepancy reasons as a JSON array.
    /// </summary>
    public string? Reasons { get; private set; }

    /// <summary>
    /// Gets the tolerances the run was evaluated with, as a JSON array.
    /// </summary>
    public string? ToleranceSnapshot { get; private set; }

    /// <summary>
    /// Gets when the invoice was evaluated.
    /// </summary>
    public DateTime EvaluatedAt { get; } = evaluatedAt;

    /// <summary>
    /// Gets who ran the match.
    /// </summary>
    public Guid? EvaluatedBy { get; private set; }

    /// <summary>
    /// Gets when the payment was blocked.
    /// </summary>
    public DateTime? BlockedAt { get; private set; }

    /// <summary>
    /// Gets when the payment block was lifted (or never applied).
    /// </summary>
    public DateTime? ReleasedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the run blocks the payment.
    /// </summary>
    public bool IsBlocking => InvoiceMatchStatuses.IsBlocking(Status);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Describes what was matched and how the run started.
    /// </summary>
    /// <param name="purchaseOrderId">The purchase order, when one was found.</param>
    /// <param name="supplierId">The supplier of the invoice.</param>
    /// <param name="trigger">What started the run (see <see cref="MatchTriggers"/>).</param>
    /// <param name="reference">The source and the value of the order reference.</param>
    /// <param name="evaluatedBy">Who ran the match.</param>
    public void Describe(Guid? purchaseOrderId, Guid? supplierId, string trigger, (string Source, string? Value) reference, Guid? evaluatedBy)
    {
        PurchaseOrderId = purchaseOrderId;
        SupplierId = supplierId;
        Trigger = CatalogText.Required(trigger, 20, nameof(trigger));
        ReferenceSource = CatalogText.Required(reference.Source, 20, nameof(reference));
        ReferenceValue = CatalogText.Optional(reference.Value, ShortTextMaxLength, nameof(reference));
        EvaluatedBy = evaluatedBy;
    }

    /// <summary>
    /// Stores the totals, the reasons and the tolerances of the evaluation and stamps the block or the release.
    /// </summary>
    /// <param name="figures">The totals.</param>
    /// <param name="reasons">The discrepancy reasons as a JSON array.</param>
    /// <param name="toleranceSnapshot">The tolerances as a JSON array.</param>
    /// <param name="at">When the run was stored.</param>
    public void Measure(InvoiceMatchFigures figures, string? reasons, string? toleranceSnapshot, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(figures);
        Currency = CatalogText.Optional(figures.Currency, 10, nameof(figures));
        OrderedTotal = figures.OrderedTotal;
        ReceivedTotal = figures.ReceivedTotal;
        InvoicedTotal = figures.InvoicedTotal;
        VarianceAmount = figures.VarianceAmount;
        VariancePercent = figures.VariancePercent;
        GrIrAmount = figures.GrIrAmount;
        PriceVarianceAmount = figures.PriceVarianceAmount;
        LineCount = figures.LineCount;
        DiscrepancyCount = figures.DiscrepancyCount;
        Reasons = reasons;
        ToleranceSnapshot = toleranceSnapshot;
        BlockedAt = IsBlocking ? at : null;
        ReleasedAt = IsBlocking ? null : at;
    }

    /// <summary>
    /// Marks the run as superseded by a later one.
    /// </summary>
    public void Supersede() => IsCurrent = false;

    /// <summary>
    /// Moves the run to another status, keeping the block and release stamps.
    /// </summary>
    /// <param name="status">The new status.</param>
    public void MoveTo(string status) => Status = CatalogText.Required(status, 30, nameof(status));

    /// <summary>
    /// Releases the run into a clearing status.
    /// </summary>
    /// <param name="status">The clearing status.</param>
    /// <param name="at">When the block was lifted.</param>
    public void Release(string status, DateTime at)
    {
        Status = CatalogText.Required(status, 30, nameof(status));
        ReleasedAt = at;
    }

    /// <summary>
    /// Refreshes the figures that follow the acceptance of discrepant lines.
    /// </summary>
    /// <param name="discrepancyCount">The discrepant lines left.</param>
    /// <param name="grIrAmount">The accrual the lines clear.</param>
    public void Recount(int discrepancyCount, decimal grIrAmount)
    {
        DiscrepancyCount = discrepancyCount;
        GrIrAmount = grIrAmount;
        PriceVarianceAmount = Math.Max(Math.Round(InvoicedTotal - grIrAmount, 2, MidpointRounding.AwayFromZero), 0m);
    }
}
