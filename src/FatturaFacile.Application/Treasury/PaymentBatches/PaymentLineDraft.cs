// <copyright file="PaymentLineDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// One payment of a payment batch to create.
/// </summary>
/// <param name="RecipientType">The kind of recipient, "supplier" when <see langword="null"/>.</param>
/// <param name="RecipientId">The recipient record, if any.</param>
/// <param name="RecipientName">The name of the recipient.</param>
/// <param name="RecipientIban">The IBAN of the recipient.</param>
/// <param name="RecipientBic">The BIC of the recipient, if known.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency, the one of the batch when <see langword="null"/>.</param>
/// <param name="RemittanceReference">The remittance information, "Payment for invoices" when <see langword="null"/>.</param>
/// <param name="StructuredCreditorRef">The structured creditor reference, if any.</param>
/// <param name="InvoiceId">The supplier invoice the payment settles, if any.</param>
public sealed record PaymentLineDraft(
    string? RecipientType,
    Guid? RecipientId,
    string RecipientName,
    string RecipientIban,
    string? RecipientBic,
    decimal Amount,
    string? Currency,
    string? RemittanceReference,
    string? StructuredCreditorRef,
    Guid? InvoiceId)
{
    /// <summary>Gets the end-to-end identification the caller chose, generated when <see langword="null"/>.</summary>
    public string? EndToEndId { get; init; }
}
