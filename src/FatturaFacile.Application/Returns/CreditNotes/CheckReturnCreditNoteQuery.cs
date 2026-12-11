// <copyright file="CheckReturnCreditNoteQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// Previews the fiscal rules of the credit note of a customer return ("POST /api/v1/returns/credit-note-check"); nothing is
/// stored.
/// </summary>
public sealed record CheckReturnCreditNoteQuery : IQuery<CreditNoteCheckDto>
{
    /// <summary>Gets the customer return (required).</summary>
    public Optional<Guid?> CustomerReturnId { get; init; }

    /// <summary>Gets the date of the credit note (default today).</summary>
    public Optional<DateOnly?> CreditNoteDate { get; init; }
}
