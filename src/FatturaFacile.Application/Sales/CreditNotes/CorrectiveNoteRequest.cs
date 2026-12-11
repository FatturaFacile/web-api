// <copyright file="CorrectiveNoteRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Invoices;

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// What a credit note or a debit note is issued from.
/// </summary>
/// <param name="OriginalInvoiceId">The posted invoice that is corrected.</param>
/// <param name="Kind">The kind of note.</param>
/// <param name="Date">The document date, or <see langword="null"/> for today.</param>
/// <param name="DueDate">The due date of a debit note, or <see langword="null"/> for the default.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Items">The lines.</param>
/// <param name="VatNature">The VAT nature stated for the whole note, if any.</param>
public sealed record CorrectiveNoteRequest(
    Guid OriginalInvoiceId,
    CorrectiveNoteKind Kind,
    DateOnly? Date,
    DateOnly? DueDate,
    string? Notes,
    IReadOnlyList<InvoiceLineInput> Items,
    string? VatNature = null);
