// <copyright file="IssueDebitNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// Issues a debit note on a posted invoice ("POST /api/v1/invoicing/debit-notes").
/// </summary>
public sealed record IssueDebitNoteCommand : ICommand<InvoiceDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the posted invoice that is charged more (required, must exist).
    /// </summary>
    public Optional<Guid?> OriginalInvoiceId { get; init; }

    /// <summary>
    /// Gets the document date (today when omitted).
    /// </summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>
    /// Gets the due date (not before the date; thirty days after the date when omitted).
    /// </summary>
    public Optional<DateOnly?> DueDate { get; init; }

    /// <summary>
    /// Gets the notes (at most 2000 characters).
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the charged lines (required, at least one; quantities and prices above zero, discounts below 100).
    /// </summary>
    public Optional<IReadOnlyList<InvoiceLineInput>?> Items { get; init; }
}
