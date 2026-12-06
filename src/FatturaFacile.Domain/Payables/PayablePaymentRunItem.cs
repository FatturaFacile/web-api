// <copyright file="PayablePaymentRunItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// A row of a payment run (table "ap_payment_run_items"): an invoice to pay, or a credit note offset against the invoices.
/// </summary>
/// <param name="paymentRunId">The payment run.</param>
/// <param name="openItemId">The open item of the row.</param>
/// <param name="supplierId">The supplier.</param>
/// <param name="kind">The kind of the row (see <see cref="PayableKinds"/>).</param>
/// <param name="selectionReason">Why the row is in the run (see <see cref="PayableSelectionReasons"/>).</param>
public sealed class PayablePaymentRunItem(Guid paymentRunId, Guid openItemId, Guid supplierId, string kind, string selectionReason) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the payment run.
    /// </summary>
    public Guid PaymentRunId { get; } = paymentRunId;

    /// <summary>
    /// Gets the open item.
    /// </summary>
    public Guid OpenItemId { get; } = openItemId;

    /// <summary>
    /// Gets the transfer that pays the row.
    /// </summary>
    public Guid? TransferId { get; private set; }

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid SupplierId { get; } = supplierId;

    /// <summary>
    /// Gets the kind of the row.
    /// </summary>
    public string Kind { get; } = kind;

    /// <summary>
    /// Gets why the row is in the run.
    /// </summary>
    public string SelectionReason { get; } = selectionReason;

    /// <summary>
    /// Gets the open amount when the run was prepared.
    /// </summary>
    public decimal OpenAmount { get; private set; }

    /// <summary>
    /// Gets the cash discount percentage taken.
    /// </summary>
    public decimal? SkontoPercentage { get; private set; }

    /// <summary>
    /// Gets the deadline of the cash discount.
    /// </summary>
    public DateOnly? SkontoDeadline { get; private set; }

    /// <summary>
    /// Gets the cash discount taken.
    /// </summary>
    public decimal SkontoAmount { get; private set; }

    /// <summary>
    /// Gets the credit notes applied to the invoice.
    /// </summary>
    public decimal CreditAppliedAmount { get; private set; }

    /// <summary>
    /// Gets the cash to transfer for the invoice.
    /// </summary>
    public decimal CashAmount { get; private set; }

    /// <summary>
    /// Gets the amount of the credit note used.
    /// </summary>
    public decimal CreditUsedAmount { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the figures of the planned row.
    /// </summary>
    /// <param name="item">The planned row.</param>
    /// <param name="transferId">The transfer that pays it, or <see langword="null"/>.</param>
    public void Apply(PlannedItem item, Guid? transferId)
    {
        ArgumentNullException.ThrowIfNull(item);
        TransferId = transferId;
        OpenAmount = item.OpenAmount;
        SkontoPercentage = item.SkontoPercentage;
        SkontoDeadline = item.SkontoDeadline;
        SkontoAmount = item.SkontoAmount;
        CreditAppliedAmount = item.CreditAppliedAmount;
        CashAmount = item.CashAmount;
        CreditUsedAmount = item.CreditUsedAmount;
    }
}
