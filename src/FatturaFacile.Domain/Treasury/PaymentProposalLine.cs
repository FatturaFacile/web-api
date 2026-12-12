// <copyright file="PaymentProposalLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// An invoice of a payment proposal, table "treasury_payment_proposal_lines" (Laravel "PaymentProposalLine").
/// </summary>
public sealed class PaymentProposalLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentProposalLine"/> class.
    /// </summary>
    /// <param name="paymentProposalId">The proposal.</param>
    /// <param name="passiveInvoiceId">The supplier invoice.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="selectionReason">Why the invoice is proposed, see <see cref="PaymentProposalReasons"/>.</param>
    /// <param name="dueDate">The due date of the invoice, if any.</param>
    /// <param name="discountDeadline">The last day of the early payment discount, if the invoice is proposed for it.</param>
    /// <param name="openAmount">The amount still open on the invoice.</param>
    /// <param name="discountAmount">The early payment discount taken.</param>
    /// <param name="amount">The amount to pay: the open amount less the discount.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public PaymentProposalLine(
        Guid paymentProposalId,
        Guid passiveInvoiceId,
        Guid supplierId,
        string selectionReason,
        DateOnly? dueDate,
        DateOnly? discountDeadline,
        decimal openAmount,
        decimal discountAmount,
        decimal amount)
    {
        PaymentProposalId = paymentProposalId;
        PassiveInvoiceId = passiveInvoiceId;
        SupplierId = supplierId;
        SelectionReason = CatalogText.Required(selectionReason, 20, nameof(selectionReason));
        DueDate = dueDate;
        DiscountDeadline = discountDeadline;
        OpenAmount = openAmount;
        DiscountAmount = discountAmount;
        Amount = amount;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentProposalLine"/> class for the persistence layer.
    /// </summary>
    private PaymentProposalLine()
    {
        SelectionReason = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the proposal.
    /// </summary>
    public Guid PaymentProposalId { get; }

    /// <summary>
    /// Gets the supplier invoice.
    /// </summary>
    public Guid PassiveInvoiceId { get; }

    /// <summary>
    /// Gets the supplier.
    /// </summary>
    public Guid SupplierId { get; }

    /// <summary>
    /// Gets why the invoice is proposed, see <see cref="PaymentProposalReasons"/>.
    /// </summary>
    public string SelectionReason { get; }

    /// <summary>
    /// Gets the due date of the invoice, or <see langword="null"/>.
    /// </summary>
    public DateOnly? DueDate { get; }

    /// <summary>
    /// Gets the last day of the early payment discount, or <see langword="null"/>.
    /// </summary>
    public DateOnly? DiscountDeadline { get; }

    /// <summary>
    /// Gets the amount still open on the invoice when the proposal was prepared.
    /// </summary>
    public decimal OpenAmount { get; }

    /// <summary>
    /// Gets the early payment discount taken.
    /// </summary>
    public decimal DiscountAmount { get; }

    /// <summary>
    /// Gets the amount to pay.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Gets the supplier payment that closed the early payment discount once the bank executed the payment, or <see langword="null"/>.
    /// </summary>
    public Guid? DiscountPaymentId { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the supplier payment that closed the early payment discount.
    /// </summary>
    /// <param name="paymentId">The supplier payment.</param>
    public void RecordDiscountPayment(Guid paymentId) => DiscountPaymentId = paymentId;
}
