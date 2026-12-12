// <copyright file="PaymentBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// A payment batch as the API shows it (Laravel "PaymentBatchResource").
/// </summary>
/// <param name="Id">The batch.</param>
/// <param name="BankAccountId">The bank account the payments leave.</param>
/// <param name="BatchReference">The reference.</param>
/// <param name="PaymentMethod">The payment method.</param>
/// <param name="Format">The payment file format.</param>
/// <param name="PainVersion">The pain.001 version.</param>
/// <param name="ExecutionDate">The day the bank executes the payments.</param>
/// <param name="TotalAmount">The sum of the payments.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ItemCount">The number of payments.</param>
/// <param name="Status">The status.</param>
/// <param name="ExportedAt">When the pain.001 file was exported.</param>
/// <param name="CreatedAt">When the batch was created.</param>
/// <param name="UpdatedAt">When the batch was last changed.</param>
/// <param name="Lines">The payments.</param>
public sealed record PaymentBatchDto(
    Guid Id,
    Guid BankAccountId,
    string BatchReference,
    string PaymentMethod,
    string Format,
    string PainVersion,
    DateOnly ExecutionDate,
    decimal TotalAmount,
    string Currency,
    int ItemCount,
    string Status,
    DateTime? ExportedAt,
    DateTime? CreatedAt,
    DateTime? UpdatedAt,
    IReadOnlyList<PaymentLineDto>? Lines);
