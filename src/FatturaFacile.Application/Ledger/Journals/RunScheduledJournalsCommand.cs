// <copyright file="RunScheduledJournalsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Posts every recurring journal run due, then every automatic reversal due, up to a day (Laravel "RecurringJournalController@runScheduled"
/// and the nightly "general-ledger:run-scheduled" command). What cannot be posted is reported and the rest goes on.
/// </summary>
public sealed record RunScheduledJournalsCommand : ICommand<ScheduledJournalsDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the day everything due on or before is run; today (in the time zone of the tenant) when empty.
    /// </summary>
    public DateOnly? AsOf { get; init; }
}
