// <copyright file="PaymentLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// A payment of a batch as the API shows it (Laravel "PaymentLineResource").
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="PaymentBatchId">The batch.</param>
/// <param name="LineNumber">The position in the batch.</param>
/// <param name="RecipientType">The kind of recipient.</param>
/// <param name="RecipientName">The name of the recipient.</param>
/// <param name="RecipientIban">The IBAN of the recipient.</param>
/// <param name="RecipientBic">The BIC of the recipient, if known.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="RemittanceReference">The remittance information.</param>
/// <param name="Status">The status: pending, executed, rejected or cancelled.</param>
/// <param name="ErrorCode">The code of the rejection, if any.</param>
/// <param name="ErrorMessage">The reason of the rejection or cancellation, if any.</param>
/// <param name="ExecutionDate">The day the bank executes the payment.</param>
public sealed record PaymentLineDto(
    Guid Id,
    Guid PaymentBatchId,
    int LineNumber,
    string RecipientType,
    string RecipientName,
    string RecipientIban,
    string? RecipientBic,
    decimal Amount,
    string Currency,
    string? RemittanceReference,
    string Status,
    string? ErrorCode,
    string? ErrorMessage,
    DateOnly ExecutionDate);
