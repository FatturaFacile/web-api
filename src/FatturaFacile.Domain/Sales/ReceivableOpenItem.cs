// <copyright file="ReceivableOpenItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Receivables;

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// An open item of the receivables (table "receivable_items", Laravel "ReceivableItem"): one installment of an invoice or debit
/// note, settled by allocations (payments, credit notes, write-offs, discounts). The open amount and the status are derived
/// from the live allocations by <see cref="ApplyBalance"/>.
/// </summary>
/// <param name="customerId">The customer (a contact).</param>
/// <param name="invoiceId">The invoice the installment belongs to.</param>
/// <param name="sequence">The number of the installment inside the invoice.</param>
public sealed class ReceivableOpenItem(Guid customerId, Guid? invoiceId, int sequence) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The document type of an invoice.</summary>
    public const string DocumentInvoice = "invoice";

    /// <summary>The document type of a debit note.</summary>
    public const string DocumentDebitNote = "debit_note";

    /// <summary>The maximum length of the dispute reason.</summary>
    public const int DisputeReasonMaxLength = 500;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the customer.
    /// </summary>
    public Guid CustomerId { get; private set; } = customerId;

    /// <summary>
    /// Gets the invoice.
    /// </summary>
    public Guid? InvoiceId { get; } = invoiceId;

    /// <summary>
    /// Gets the number of the installment.
    /// </summary>
    public int Sequence { get; } = sequence;

    /// <summary>
    /// Gets the document type ("invoice" or "debit_note").
    /// </summary>
    public string DocumentType { get; private set; } = DocumentInvoice;

    /// <summary>
    /// Gets the number of the document.
    /// </summary>
    public string? DocumentNumber { get; private set; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; private set; } = "EUR";

    /// <summary>
    /// Gets the original amount of the installment.
    /// </summary>
    public decimal OriginalAmount { get; private set; }

    /// <summary>
    /// Gets the amount still to be collected.
    /// </summary>
    public decimal OpenAmount { get; private set; }

    /// <summary>
    /// Gets the issue date.
    /// </summary>
    public DateOnly IssueDate { get; private set; }

    /// <summary>
    /// Gets the due date.
    /// </summary>
    public DateOnly DueDate { get; private set; }

    /// <summary>
    /// Gets the value date of the latest allocation.
    /// </summary>
    public DateOnly? ValueDate { get; private set; }

    /// <summary>
    /// Gets the stored status, a wire value of <see cref="ReceivableStatus"/>.
    /// </summary>
    public string Status { get; private set; } = ReceivableStatus.Open.ToWire();

    /// <summary>
    /// Gets the reason of the dispute.
    /// </summary>
    public string? DisputeReason { get; private set; }

    /// <summary>
    /// Gets when the item was disputed.
    /// </summary>
    public DateTime? DisputedAt { get; private set; }

    /// <summary>
    /// Gets a value indicating whether something is still to be collected.
    /// </summary>
    public bool IsOpen => OpenAmount > 0m && !IsWrittenOff;

    /// <summary>
    /// Gets a value indicating whether the item was written off.
    /// </summary>
    public bool IsWrittenOff => string.Equals(Status, ReceivableStatus.WrittenOff.ToWire(), StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Refreshes the descriptive fields from the invoice; a new item starts fully open.
    /// </summary>
    /// <param name="customer">The customer.</param>
    /// <param name="documentType">The document type.</param>
    /// <param name="documentNumber">The document number.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="originalAmount">The amount of the installment.</param>
    /// <param name="issueDate">The issue date.</param>
    /// <param name="dueDate">The due date.</param>
    public void Describe(Guid customer, string documentType, string? documentNumber, string currency, decimal originalAmount, DateOnly issueDate, DateOnly dueDate)
    {
        var isNew = OriginalAmount == 0m && OpenAmount == 0m;
        CustomerId = customer;
        DocumentType = documentType;
        DocumentNumber = documentNumber;
        Currency = currency;
        OriginalAmount = originalAmount;
        IssueDate = issueDate;
        DueDate = dueDate;
        if (isNew)
        {
            OpenAmount = originalAmount;
            Status = ReceivableStatus.Open.ToWire();
        }
    }

    /// <summary>
    /// Stores the balance computed from the live allocations.
    /// </summary>
    /// <param name="openAmount">The amount still open.</param>
    /// <param name="status">The status.</param>
    /// <param name="valueDate">The latest value date.</param>
    public void ApplyBalance(decimal openAmount, ReceivableStatus status, DateOnly? valueDate)
    {
        OpenAmount = openAmount;
        Status = status.ToWire();
        ValueDate = valueDate;
    }

    /// <summary>
    /// Opens or clears a dispute.
    /// </summary>
    /// <param name="disputed">Whether the item is disputed.</param>
    /// <param name="reason">The reason of the dispute.</param>
    /// <param name="at">When.</param>
    public void SetDispute(bool disputed, string? reason, DateTime at)
    {
        DisputeReason = disputed ? reason : null;
        DisputedAt = disputed ? at : null;
    }

    /// <summary>
    /// Gets the number of days past the due date.
    /// </summary>
    /// <param name="today">The reference day.</param>
    /// <returns>Zero when not due yet.</returns>
    public int DaysPastDue(DateOnly today) => Math.Max(0, today.DayNumber - DueDate.DayNumber);

    /// <summary>
    /// Gets the status shown to the client: an open or partially paid item past its due date is overdue.
    /// </summary>
    /// <param name="today">The reference day.</param>
    /// <returns>The wire status.</returns>
    public string EffectiveStatus(DateOnly today) =>
        (string.Equals(Status, ReceivableStatus.Open.ToWire(), StringComparison.Ordinal) || string.Equals(Status, ReceivableStatus.PartiallyPaid.ToWire(), StringComparison.Ordinal)) && DueDate < today
            ? ReceivableStatus.Overdue.ToWire()
            : Status;

    /// <summary>
    /// Converts the item into the immutable record the receivables calculators work on.
    /// </summary>
    /// <param name="today">The reference day.</param>
    /// <returns>The record, without allocations.</returns>
    public Receivables.ReceivableItem ToCalculatorItem(DateOnly today) => new(
        Id,
        CustomerId,
        InvoiceId,
        Sequence,
        DocumentType,
        DocumentNumber ?? string.Empty,
        Currency,
        OriginalAmount,
        OpenAmount,
        IssueDate,
        DueDate,
        ValueDate,
        ReceivablesWire.ParseStatus(Status),
        DaysPastDue(today),
        DisputeReason,
        []);
}
