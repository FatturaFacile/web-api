// <copyright file="PaymentLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// One credit transfer of a payment batch, table "payment_lines" (Laravel "PaymentLine").
/// </summary>
public sealed class PaymentLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The longest recipient name.</summary>
    public const int RecipientNameMaxLength = 255;

    /// <summary>The longest IBAN.</summary>
    public const int IbanMaxLength = 34;

    /// <summary>The longest remittance information.</summary>
    public const int RemittanceMaxLength = 140;

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentLine"/> class, pending.
    /// </summary>
    /// <param name="paymentBatchId">The batch.</param>
    /// <param name="lineNumber">The position in the batch.</param>
    /// <param name="recipientName">The name of the recipient.</param>
    /// <param name="recipientIban">The IBAN of the recipient, without spaces.</param>
    /// <param name="amount">The amount.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="instructionId">The instruction identification.</param>
    /// <param name="endToEndId">The end-to-end identification.</param>
    /// <param name="executionDate">The day the bank executes the payment.</param>
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
    public PaymentLine(Guid paymentBatchId, int lineNumber, string recipientName, string recipientIban, decimal amount, string currency, string instructionId, string endToEndId, DateOnly executionDate)
    {
        PaymentBatchId = paymentBatchId;
        LineNumber = lineNumber;
        RecipientType = "supplier";
        RecipientName = CatalogText.Required(recipientName, RecipientNameMaxLength, nameof(recipientName));
        RecipientIban = CatalogText.Required(recipientIban, IbanMaxLength, nameof(recipientIban));
        Amount = amount;
        Currency = CatalogText.Required(currency, 3, nameof(currency)).ToUpperInvariant();
        InstructionId = CatalogText.Required(instructionId, 50, nameof(instructionId));
        EndToEndId = CatalogText.Required(endToEndId, 50, nameof(endToEndId));
        ExecutionDate = executionDate;
        Status = PaymentLineStatuses.Pending;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PaymentLine"/> class for the persistence layer.
    /// </summary>
    private PaymentLine()
    {
        RecipientType = string.Empty;
        RecipientName = string.Empty;
        RecipientIban = string.Empty;
        Currency = string.Empty;
        InstructionId = string.Empty;
        EndToEndId = string.Empty;
        Status = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the batch.</summary>
    public Guid PaymentBatchId { get; }

    /// <summary>Gets the position in the batch, from 1.</summary>
    public int LineNumber { get; }

    /// <summary>Gets the kind of recipient (supplier, customer, employee or tax authority).</summary>
    public string RecipientType { get; private set; }

    /// <summary>Gets the recipient record, if any.</summary>
    public Guid? RecipientId { get; private set; }

    /// <summary>Gets the name of the recipient.</summary>
    public string RecipientName { get; }

    /// <summary>Gets the IBAN of the recipient.</summary>
    public string RecipientIban { get; }

    /// <summary>Gets the BIC of the recipient, if known.</summary>
    public string? RecipientBic { get; private set; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; }

    /// <summary>Gets the instruction identification.</summary>
    public string InstructionId { get; }

    /// <summary>Gets the end-to-end identification, which the bank gives back in the status report.</summary>
    public string EndToEndId { get; }

    /// <summary>Gets the unstructured remittance information.</summary>
    public string? RemittanceReference { get; private set; }

    /// <summary>Gets the structured creditor reference, if the invoice has one.</summary>
    public string? StructuredCreditorRef { get; private set; }

    /// <summary>Gets the supplier invoice the payment settles, if any.</summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>Gets the status, see <see cref="PaymentLineStatuses"/>.</summary>
    public string Status { get; private set; }

    /// <summary>Gets the day the bank executes the payment.</summary>
    public DateOnly ExecutionDate { get; }

    /// <summary>Gets the code of the rejection, if the bank rejected the payment.</summary>
    public string? ErrorCode { get; private set; }

    /// <summary>Gets the reason of the rejection or of the cancellation.</summary>
    public string? ErrorMessage { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the recipient record and the references of the payment.
    /// </summary>
    /// <param name="recipientType">The kind of recipient.</param>
    /// <param name="recipientId">The recipient record, if any.</param>
    /// <param name="recipientBic">The BIC of the recipient, if known.</param>
    /// <param name="remittanceReference">The unstructured remittance information.</param>
    /// <param name="structuredCreditorRef">The structured creditor reference, if any.</param>
    /// <param name="invoiceId">The supplier invoice, if any.</param>
    public void SetReferences(string recipientType, Guid? recipientId, string? recipientBic, string? remittanceReference, string? structuredCreditorRef, Guid? invoiceId)
    {
        RecipientType = CatalogText.Required(recipientType, 30, nameof(recipientType));
        RecipientId = recipientId;
        RecipientBic = CatalogText.Optional(recipientBic, 11, nameof(recipientBic));
        RemittanceReference = CatalogText.Optional(remittanceReference, RemittanceMaxLength, nameof(remittanceReference));
        StructuredCreditorRef = CatalogText.Optional(structuredCreditorRef, 50, nameof(structuredCreditorRef));
        InvoiceId = invoiceId;
    }

    /// <summary>
    /// Records that the bank executed the payment.
    /// </summary>
    public void Execute() => Status = PaymentLineStatuses.Executed;

    /// <summary>
    /// Records that the bank statement shows the payment (reconciliation).
    /// </summary>
    public void Clear() => Status = PaymentLineStatuses.Cleared;

    /// <summary>
    /// Records that the bank rejected the payment.
    /// </summary>
    /// <param name="code">The ISO 20022 reason code.</param>
    /// <param name="message">The additional information of the bank.</param>
    public void Reject(string code, string message)
    {
        Status = PaymentLineStatuses.Rejected;
        ErrorCode = CatalogText.Required(code, 30, nameof(code));
        ErrorMessage = message;
    }

    /// <summary>
    /// Cancels the payment with its batch.
    /// </summary>
    /// <param name="reason">Why the batch is cancelled.</param>
    public void Cancel(string reason)
    {
        Status = PaymentLineStatuses.Cancelled;
        ErrorMessage = reason;
    }
}
