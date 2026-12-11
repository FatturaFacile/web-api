// <copyright file="IssueReturnCreditNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.CreditNotes;

/// <summary>
/// Issues the credit note of a customer return ("POST /api/v1/returns/credit-notes"); only an approver of the returns can.
/// </summary>
public sealed record IssueReturnCreditNoteCommand : ICommand<ReturnCreditNoteDto>, ITransactionalRequest
{
    /// <summary>The maximum length of the notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>Gets the customer return (required).</summary>
    public Optional<Guid?> CustomerReturnId { get; init; }

    /// <summary>Gets the date of the credit note (default today).</summary>
    public Optional<DateOnly?> Date { get; init; }

    /// <summary>Gets a value indicating whether to state nature N2.2 with no VAT (default what the fiscal check proposes).</summary>
    public Optional<bool?> ApplyN22 { get; init; }

    /// <summary>Gets the notes of the credit note.</summary>
    public Optional<string?> Notes { get; init; }
}
