// <copyright file="ApplyCreditNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.CreditNotes;

/// <summary>
/// Applies (part of) a posted credit note to an open invoice of the same customer
/// ("POST /api/v1/invoicing/credit-notes/{creditNoteId}/apply"): the applied amount counts as collected on the invoice.
/// </summary>
/// <param name="CreditNoteId">The credit note that is applied.</param>
public sealed record ApplyCreditNoteCommand(Guid CreditNoteId) : ICommand<CreditNoteApplicationDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the invoice the credit is applied to (required, must exist).
    /// </summary>
    public Optional<Guid?> TargetInvoiceId { get; init; }

    /// <summary>
    /// Gets the amount to apply (required, greater than zero, two decimals).
    /// </summary>
    public Optional<decimal?> Amount { get; init; }
}
