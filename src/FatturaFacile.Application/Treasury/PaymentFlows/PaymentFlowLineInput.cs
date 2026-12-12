// <copyright file="PaymentFlowLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentFlows;

/// <summary>One payment of a payment file.</summary>
/// <param name="RecipientName">The recipient.</param>
/// <param name="RecipientIban">The IBAN of the recipient.</param>
/// <param name="RecipientBic">The BIC of the recipient.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency, the one of the file when left out.</param>
/// <param name="RemittanceReference">The remittance information.</param>
/// <param name="StructuredCreditorRef">The QR or ISO 11649 reference.</param>
/// <param name="EndToEndId">The end-to-end identification, generated when left out.</param>
/// <param name="InvoiceId">The supplier invoice the payment settles.</param>
public sealed record PaymentFlowLineInput(
    string? RecipientName,
    string? RecipientIban,
    string? RecipientBic,
    decimal? Amount,
    string? Currency,
    string? RemittanceReference,
    string? StructuredCreditorRef,
    string? EndToEndId,
    Guid? InvoiceId);
