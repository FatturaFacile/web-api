// <copyright file="PaymentProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// A proposal to pay the supplier invoices that fall due: prepared by one person, approved or rejected by another, table
/// "treasury_payment_proposals" (Laravel "PaymentProposal").
/// </summary>
public sealed class PaymentProposal : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest proposal number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The longest rejection reason.</summary>
    public const int ReasonMaxLength = 1000;

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentProposal"/> class.
    /// </summary>
    /// <param name="proposalNumber">The number, unique in the tenant.</param>
    /// <param name="bankAccountId">The bank account the payments leave.</param>
    /// <param name="format">The payment file format, see <see cref="PaymentProposalFormats"/>.</param>
    /// <param name="executionDate">The day the bank executes the payments.</param>
    /// <param name="dueUntil">The last due date the proposal covers.</param>
    /// <param name="includeDiscounts">Whether the invoices with an open early payment discount are proposed.</param>
    /// <param name="currency">The currency of the bank account.</param>
    /// <param name="totalAmount">The amount to pay.</param>
    /// <param name="totalDiscount">The early payment discounts taken.</param>
    /// <param name="itemCount">The number of invoices.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public PaymentProposal(
        string proposalNumber,
        Guid bankAccountId,
        string format,
        DateOnly executionDate,
        DateOnly dueUntil,
        bool includeDiscounts,
        string currency,
        decimal totalAmount,
        decimal totalDiscount,
        int itemCount)
    {
        ProposalNumber = CatalogText.Required(proposalNumber, NumberMaxLength, nameof(proposalNumber));
        BankAccountId = bankAccountId;
        Status = PaymentProposalStatuses.Draft;
        Format = CatalogText.Required(format, 30, nameof(format));
        ExecutionDate = executionDate;
        DueUntil = dueUntil;
        IncludeDiscounts = includeDiscounts;
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        TotalAmount = totalAmount;
        TotalDiscount = totalDiscount;
        ItemCount = itemCount;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentProposal"/> class for the persistence layer.
    /// </summary>
    private PaymentProposal()
    {
        ProposalNumber = string.Empty;
        Status = string.Empty;
        Format = string.Empty;
        Currency = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the number.
    /// </summary>
    public string ProposalNumber { get; }

    /// <summary>
    /// Gets the bank account the payments leave.
    /// </summary>
    public Guid BankAccountId { get; }

    /// <summary>
    /// Gets the status, see <see cref="PaymentProposalStatuses"/>.
    /// </summary>
    public string Status { get; private set; }

    /// <summary>
    /// Gets the payment file format, see <see cref="PaymentProposalFormats"/>.
    /// </summary>
    public string Format { get; }

    /// <summary>
    /// Gets the day the bank executes the payments.
    /// </summary>
    public DateOnly ExecutionDate { get; }

    /// <summary>
    /// Gets the last due date the proposal covers.
    /// </summary>
    public DateOnly DueUntil { get; }

    /// <summary>
    /// Gets a value indicating whether the invoices with an open early payment discount are proposed.
    /// </summary>
    public bool IncludeDiscounts { get; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; }

    /// <summary>
    /// Gets the amount to pay, after the discounts.
    /// </summary>
    public decimal TotalAmount { get; }

    /// <summary>
    /// Gets the early payment discounts taken.
    /// </summary>
    public decimal TotalDiscount { get; }

    /// <summary>
    /// Gets the number of invoices.
    /// </summary>
    public int ItemCount { get; }

    /// <summary>
    /// Gets the user who approved the proposal, or <see langword="null"/>.
    /// </summary>
    public Guid? ApprovedBy { get; private set; }

    /// <summary>
    /// Gets when the proposal was approved, or <see langword="null"/>.
    /// </summary>
    public DateTime? ApprovedAt { get; private set; }

    /// <summary>
    /// Gets why the proposal was rejected, or <see langword="null"/>.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Gets the payment batch the approval created, or <see langword="null"/> (the payment batches are a later slice of the module).
    /// </summary>
    public Guid? PaymentBatchId { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the proposal still waits for a decision.
    /// </summary>
    public bool IsDraft => string.Equals(Status, PaymentProposalStatuses.Draft, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Approves the proposal: it becomes converted.
    /// </summary>
    /// <param name="approver">The user who approves.</param>
    /// <param name="at">When the proposal is approved.</param>
    /// <param name="paymentBatchId">The payment batch the approval created, if any.</param>
    public void Approve(Guid approver, DateTime at, Guid? paymentBatchId)
    {
        Status = PaymentProposalStatuses.Converted;
        ApprovedBy = approver;
        ApprovedAt = at;
        PaymentBatchId = paymentBatchId;
    }

    /// <summary>
    /// Rejects the proposal.
    /// </summary>
    /// <param name="reason">Why the proposal is rejected.</param>
    public void Reject(string reason)
    {
        Status = PaymentProposalStatuses.Rejected;
        RejectionReason = CatalogText.Required(reason, ReasonMaxLength, nameof(reason));
    }
}
