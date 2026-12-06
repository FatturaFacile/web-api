// <copyright file="InvoiceMatchLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// The comparison of one invoice line with its order line (table "invoice_match_lines").
/// </summary>
/// <param name="runId">The matching run.</param>
/// <param name="lineNumber">The position of the line in the run.</param>
/// <param name="status">The outcome (see <see cref="InvoiceMatchLineStatuses"/>).</param>
public sealed class InvoiceMatchLine(Guid runId, int lineNumber, string status) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The maximum length of the description.
    /// </summary>
    public const int DescriptionMaxLength = 255;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the matching run.
    /// </summary>
    public Guid RunId { get; } = runId;

    /// <summary>
    /// Gets the invoice line.
    /// </summary>
    public Guid? PassiveInvoiceLineId { get; private set; }

    /// <summary>
    /// Gets the order line.
    /// </summary>
    public Guid? PurchaseOrderLineId { get; private set; }

    /// <summary>
    /// Gets the position of the line in the run.
    /// </summary>
    public int LineNumber { get; } = lineNumber;

    /// <summary>
    /// Gets the description of the invoice line.
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Gets the outcome (see <see cref="InvoiceMatchLineStatuses"/>).
    /// </summary>
    public string Status { get; private set; } = CatalogText.Required(status, 30, nameof(status));

    /// <summary>
    /// Gets a value indicating whether the goods have to be received before they are billed.
    /// </summary>
    public bool ReceiptRequired { get; private set; } = true;

    /// <summary>
    /// Gets the quantity ordered.
    /// </summary>
    public decimal OrderedQuantity { get; private set; }

    /// <summary>
    /// Gets the quantity received.
    /// </summary>
    public decimal ReceivedQuantity { get; private set; }

    /// <summary>
    /// Gets the quantity billed by the earlier invoices.
    /// </summary>
    public decimal PreviouslyInvoicedQuantity { get; private set; }

    /// <summary>
    /// Gets the quantity of the invoice line.
    /// </summary>
    public decimal InvoicedQuantity { get; private set; }

    /// <summary>
    /// Gets the price of the order.
    /// </summary>
    public decimal OrderedUnitPrice { get; private set; }

    /// <summary>
    /// Gets the price invoiced.
    /// </summary>
    public decimal InvoicedUnitPrice { get; private set; }

    /// <summary>
    /// Gets the invoiced quantity above the billable one.
    /// </summary>
    public decimal QuantityVariance { get; private set; }

    /// <summary>
    /// Gets the invoiced price less the ordered one.
    /// </summary>
    public decimal PriceVariance { get; private set; }

    /// <summary>
    /// Gets the price variance in percent.
    /// </summary>
    public decimal PriceVariancePercent { get; private set; }

    /// <summary>
    /// Gets the amount variance.
    /// </summary>
    public decimal AmountVariance { get; private set; }

    /// <summary>
    /// Gets the quantity variance the tolerance allows.
    /// </summary>
    public decimal AllowedQuantityVariance { get; private set; }

    /// <summary>
    /// Gets the amount variance the tolerance allows.
    /// </summary>
    public decimal AllowedAmountVariance { get; private set; }

    /// <summary>
    /// Gets the accrual the line clears.
    /// </summary>
    public decimal GrIrAmount { get; private set; }

    /// <summary>
    /// Gets the tolerance rule applied.
    /// </summary>
    public Guid? ToleranceRuleId { get; private set; }

    /// <summary>
    /// Gets the discrepancy reasons as a JSON array.
    /// </summary>
    public string? Reasons { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the line is a discrepancy.
    /// </summary>
    public bool IsBlocking => InvoiceMatchLineStatuses.IsBlocking(Status);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Ties the line to the invoice line and the order line it compares.
    /// </summary>
    /// <param name="passiveInvoiceLineId">The invoice line.</param>
    /// <param name="purchaseOrderLineId">The order line.</param>
    /// <param name="description">The description of the invoice line.</param>
    public void Link(Guid? passiveInvoiceLineId, Guid? purchaseOrderLineId, string? description)
    {
        PassiveInvoiceLineId = passiveInvoiceLineId;
        PurchaseOrderLineId = purchaseOrderLineId;
        Description = description is { Length: > DescriptionMaxLength } ? description[..DescriptionMaxLength] : description;
    }

    /// <summary>
    /// Stores the quantities and amounts of the comparison.
    /// </summary>
    /// <param name="figures">The figures.</param>
    /// <param name="toleranceRuleId">The tolerance rule applied.</param>
    /// <param name="reasons">The discrepancy reasons as a JSON array.</param>
    public void Record(InvoiceMatchLineFigures figures, Guid? toleranceRuleId, string? reasons)
    {
        ArgumentNullException.ThrowIfNull(figures);
        ReceiptRequired = figures.ReceiptRequired;
        OrderedQuantity = figures.OrderedQuantity;
        ReceivedQuantity = figures.ReceivedQuantity;
        PreviouslyInvoicedQuantity = figures.PreviouslyInvoicedQuantity;
        InvoicedQuantity = figures.InvoicedQuantity;
        OrderedUnitPrice = figures.OrderedUnitPrice;
        InvoicedUnitPrice = figures.InvoicedUnitPrice;
        QuantityVariance = figures.QuantityVariance;
        PriceVariance = figures.PriceVariance;
        PriceVariancePercent = figures.PriceVariancePercent;
        AmountVariance = figures.AmountVariance;
        AllowedQuantityVariance = figures.AllowedQuantityVariance;
        AllowedAmountVariance = figures.AllowedAmountVariance;
        GrIrAmount = figures.GrIrAmount;
        ToleranceRuleId = toleranceRuleId;
        Reasons = reasons;
    }

    /// <summary>
    /// Accepts the discrepancy: the line clears the accrual of the goods received and not yet billed.
    /// </summary>
    /// <param name="grIrAmount">The accrual the line clears.</param>
    public void Accept(decimal grIrAmount)
    {
        Status = InvoiceMatchLineStatuses.Accepted;
        GrIrAmount = grIrAmount;
    }
}
