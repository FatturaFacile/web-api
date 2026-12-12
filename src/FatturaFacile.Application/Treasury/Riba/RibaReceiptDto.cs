// <copyright file="RibaReceiptDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Treasury.Riba;

/// <summary>
/// A Ri.Ba. receipt as the API shows it (Laravel "RibaReceipt").
/// </summary>
/// <param name="Id">The receipt.</param>
/// <param name="RibaPresentationId">The presentation.</param>
/// <param name="PaymentBatchId">The payment batch.</param>
/// <param name="PaymentLineId">The payment line.</param>
/// <param name="InvoiceId">The customer invoice.</param>
/// <param name="PaymentId">The collection recorded on the invoice, while the receipt is paid.</param>
/// <param name="ReceiptNumber">The position in the batch.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Amount">The amount.</param>
/// <param name="DebtorName">The name of the customer.</param>
/// <param name="DebtorTaxCode">The tax code of the customer.</param>
/// <param name="DebtorAddress">The address of the customer.</param>
/// <param name="DebtorPostalCode">The postal code of the customer.</param>
/// <param name="DebtorCity">The city of the customer.</param>
/// <param name="DebtorAbi">The ABI of the bank of the customer.</param>
/// <param name="DebtorCab">The CAB of the bank of the customer.</param>
/// <param name="Status">The status: pending, presented, paid or unpaid.</param>
/// <param name="UnpaidAt">The day of the insoluto.</param>
/// <param name="UnpaidReason">The reason of the insoluto.</param>
/// <param name="UnpaidFee">The commission of the bank on the insoluto.</param>
/// <param name="CreatedAt">When the receipt was created.</param>
/// <param name="UpdatedAt">When the receipt was last changed.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The columns of the record, as the Laravel table holds them.")]
public sealed record RibaReceiptDto(
    Guid Id,
    Guid RibaPresentationId,
    Guid PaymentBatchId,
    Guid PaymentLineId,
    Guid InvoiceId,
    Guid? PaymentId,
    int ReceiptNumber,
    DateOnly DueDate,
    decimal Amount,
    string DebtorName,
    string DebtorTaxCode,
    string DebtorAddress,
    string DebtorPostalCode,
    string DebtorCity,
    string DebtorAbi,
    string DebtorCab,
    string Status,
    DateOnly? UnpaidAt,
    string? UnpaidReason,
    decimal? UnpaidFee,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
