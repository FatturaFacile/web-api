// <copyright file="RunRecurringJournalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Posts the next due run of a recurring journal (Laravel "RecurringJournalController@run"): refused when the template is not active
/// or nothing is due on or before the date.
/// </summary>
/// <param name="Id">The recurring journal.</param>
public sealed record RunRecurringJournalCommand(Guid Id) : ICommand<JournalDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the day the run is due on or before; today (in the time zone of the tenant) when empty.
    /// </summary>
    public DateOnly? AsOf { get; init; }
}
