// <copyright file="ChangeRecurringJournalStatusCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Pauses, resumes or ends a recurring journal (Laravel "RecurringJournalController@changeStatus"). An ended template is never run
/// again and cannot change status.
/// </summary>
/// <param name="Id">The recurring journal.</param>
public sealed record ChangeRecurringJournalStatusCommand(Guid Id) : ICommand<RecurringJournalDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the new status: active, paused or ended.
    /// </summary>
    public string? Status { get; init; }
}
