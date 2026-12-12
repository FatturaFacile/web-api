// <copyright file="RibaOpenReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// A receipt of the Ri.Ba. portfolio that waits for its outcome.
/// </summary>
/// <param name="Id">The receipt.</param>
/// <param name="PaymentBatchId">The payment batch.</param>
/// <param name="InvoiceId">The customer invoice.</param>
/// <param name="ReceiptNumber">The position in the batch.</param>
/// <param name="DebtorName">The name of the customer.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Status">The status (pending or presented).</param>
/// <param name="Overdue">Whether a presented receipt is past its due date without an outcome.</param>
public sealed record RibaOpenReceiptDto(
    Guid Id,
    Guid PaymentBatchId,
    Guid InvoiceId,
    int ReceiptNumber,
    string DebtorName,
    DateOnly DueDate,
    decimal Amount,
    string Status,
    bool Overdue);
