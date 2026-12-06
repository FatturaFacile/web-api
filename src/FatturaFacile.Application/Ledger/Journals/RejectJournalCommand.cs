// <copyright file="RejectJournalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Rejects a journal waiting for approval with a reason (Laravel "JournalEntryController@reject"): it stays as rejected for the audit
/// trail and is never posted.
/// </summary>
/// <param name="Id">The journal.</param>
public sealed record RejectJournalCommand(Guid Id) : ICommand<JournalDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the reason of the rejection.
    /// </summary>
    public string? Reason { get; init; }
}
