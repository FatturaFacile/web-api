// <copyright file="CreateRecurringJournalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Saves a recurring journal (Laravel "RecurringJournalController@store"): a balanced template that is posted at every due date.
/// </summary>
public sealed record CreateRecurringJournalCommand : ICommand<RecurringJournalDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the name.
    /// </summary>
    public string? Name { get; init; }

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string? Description { get; init; }

    /// <summary>
    /// Gets the frequency: monthly, quarterly, semiannual or yearly.
    /// </summary>
    public string? Frequency { get; init; }

    /// <summary>
    /// Gets the first run date.
    /// </summary>
    public DateOnly? StartDate { get; init; }

    /// <summary>
    /// Gets the last day a run may be due.
    /// </summary>
    public DateOnly? EndDate { get; init; }

    /// <summary>
    /// Gets a value indicating whether every run is reversed on the next day.
    /// </summary>
    public bool? ReverseNextDay { get; init; }

    /// <summary>
    /// Gets the lines of the template.
    /// </summary>
    public IReadOnlyList<JournalLineRequest>? Lines { get; init; }
}
