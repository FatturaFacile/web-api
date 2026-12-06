// <copyright file="RecurringJournalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Domain.Ledger;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// A recurring journal as the API returns it (Laravel "RecurringJournalResource"). The runs are only given by the single template.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="Name">The name.</param>
/// <param name="Description">The description.</param>
/// <param name="Frequency">The frequency.</param>
/// <param name="StartDate">The first run date.</param>
/// <param name="EndDate">The last day a run may be due.</param>
/// <param name="NextRunDate">The next run date.</param>
/// <param name="LastRunDate">The date of the last run.</param>
/// <param name="ReverseNextDay">Whether every run is reversed on the next day.</param>
/// <param name="Status">The status.</param>
/// <param name="Lines">The lines of the template.</param>
/// <param name="Runs">The runs, only for a single template.</param>
/// <param name="CreatedBy">The author.</param>
/// <param name="CreatedAt">The instant of the creation.</param>
public sealed record RecurringJournalDto(
    Guid Id,
    string Name,
    string Description,
    string Frequency,
    string StartDate,
    string? EndDate,
    string NextRunDate,
    string? LastRunDate,
    bool ReverseNextDay,
    string Status,
    IReadOnlyList<RecurringJournalLine> Lines,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] IReadOnlyList<RecurringRunDto>? Runs,
    Guid? CreatedBy,
    string? CreatedAt)
{
    /// <summary>
    /// Builds the DTO of a template.
    /// </summary>
    /// <param name="template">The template.</param>
    /// <param name="runs">The runs, or <see langword="null"/> to leave the field out.</param>
    /// <returns>The DTO.</returns>
    public static RecurringJournalDto From(RecurringJournal template, IReadOnlyList<RecurringJournalRun>? runs = null)
    {
        ArgumentNullException.ThrowIfNull(template);
        return new RecurringJournalDto(
            template.Id,
            template.Name,
            template.Description,
            template.Frequency,
            LedgerDateFormat.Day(template.StartDate),
            template.EndDate is { } end ? LedgerDateFormat.Day(end) : null,
            LedgerDateFormat.Day(template.NextRunDate),
            template.LastRunDate is { } last ? LedgerDateFormat.Day(last) : null,
            template.ReverseNextDay,
            template.Status,
            template.Lines,
            runs is null ? null : [.. runs.OrderBy(r => r.RunDate).Select(r => new RecurringRunDto(LedgerDateFormat.Day(r.RunDate), r.JournalEntryId))],
            template.CreatedBy,
            LedgerDateFormat.Instant(template.CreatedAt));
    }
}
