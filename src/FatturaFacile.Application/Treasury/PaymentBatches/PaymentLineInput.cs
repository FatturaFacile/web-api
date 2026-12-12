// <copyright file="PaymentLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// One payment of a new batch, as it was sent (the validator answers like the Laravel form request).
/// </summary>
/// <param name="RecipientName">The name of the recipient.</param>
/// <param name="RecipientIban">The IBAN of the recipient.</param>
/// <param name="RecipientBic">The BIC of the recipient.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency, the one of the batch when left out.</param>
/// <param name="RemittanceReference">The remittance information.</param>
/// <param name="InvoiceId">The supplier invoice the payment settles.</param>
public sealed record PaymentLineInput(
    string? RecipientName,
    string? RecipientIban,
    string? RecipientBic,
    decimal? Amount,
    string? Currency,
    string? RemittanceReference,
    Guid? InvoiceId);
