// <copyright file="RecurringJournalDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// The fields of a recurring journal to save.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Frequency">The frequency.</param>
/// <param name="StartDate">The first run date.</param>
/// <param name="EndDate">The last day a run may be due, if any.</param>
/// <param name="ReverseNextDay">Whether every run is reversed on the next day.</param>
/// <param name="Lines">The lines of the template.</param>
public sealed record RecurringJournalDraft(
    string Name,
    string Description,
    string Frequency,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool ReverseNextDay,
    IReadOnlyList<JournalPostingLine> Lines);
