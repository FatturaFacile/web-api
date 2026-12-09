// <copyright file="InvoiceMatchGrIrEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// A journal entry of the GR/IR accounting of a matching run: the accrual of a goods receipt or the entry of the invoice.
/// </summary>
/// <param name="JournalEntryId">The entry.</param>
/// <param name="EntryNumber">The entry number.</param>
/// <param name="PostingDate">The posting date.</param>
/// <param name="Status">The status of the entry.</param>
/// <param name="Description">The description of the entry.</param>
/// <param name="Lines">The lines.</param>
/// <param name="ClearingAmount">What the entry accrued (receipt) or cleared (invoice) on the clearing account.</param>
/// <param name="ReceiptId">The goods receipt, or <see langword="null"/> for the entry of the invoice.</param>
/// <param name="ReceiptNumber">The number of the goods receipt, or <see langword="null"/>.</param>
public sealed record InvoiceMatchGrIrEntryDto(
    Guid JournalEntryId,
    string EntryNumber,
    DateOnly PostingDate,
    string Status,
    string? Description,
    IReadOnlyList<InvoiceMatchGrIrLineDto> Lines,
    string ClearingAmount,
    Guid? ReceiptId,
    string? ReceiptNumber);
