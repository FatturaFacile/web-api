// <copyright file="IssueCreditNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// Issues a credit note on a posted invoice ("POST /api/v1/invoicing/credit-notes").
/// </summary>
public sealed record IssueCreditNoteCommand : ICommand<InvoiceDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the posted invoice that is credited (required, must exist).
    /// </summary>
    public Optional<Guid?> OriginalInvoiceId { get; init; }

    /// <summary>
    /// Gets the document date (today when omitted).
    /// </summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>
    /// Gets the credited lines (required, at least one).
    /// </summary>
    public Optional<IReadOnlyList<InvoiceLineInput>?> Items { get; init; }
}
