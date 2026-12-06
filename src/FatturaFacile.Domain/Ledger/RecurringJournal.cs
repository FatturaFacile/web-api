// <copyright file="RecurringJournal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Ledger;

/// <summary>
/// A recurring journal (Laravel "RecurringJournal", table "gl_recurring_journals"): a balanced template that is posted at every due
/// date as a manual journal. A template can ask for every run to be reversed on the next day (accrual-style entries).
/// </summary>
/// <param name="name">The name.</param>
/// <param name="description">The description.</param>
/// <param name="frequency">The frequency.</param>
/// <param name="startDate">The first run date.</param>
/// <param name="endDate">The last day a run may be due, if any.</param>
/// <param name="reverseNextDay">Whether every run is reversed on the next day.</param>
/// <param name="linesJson">The lines of the template as JSON.</param>
public sealed class RecurringJournal(
    string name,
    string description,
    string frequency,
    DateOnly startDate,
    DateOnly? endDate,
    bool reverseNextDay,
    string linesJson) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the name.
    /// </summary>
    public string Name { get; } = CatalogText.Required(name, RecurringStatuses.NameMaxLength, nameof(name));

    /// <summary>
    /// Gets the description.
    /// </summary>
    public string Description { get; } = CatalogText.Required(description, RecurringStatuses.DescriptionMaxLength, nameof(description));

    /// <summary>
    /// Gets the frequency.
    /// </summary>
    public string Frequency { get; } = RequireFrequency(frequency);

    /// <summary>
    /// Gets the first run date.
    /// </summary>
    public DateOnly StartDate { get; } = startDate;

    /// <summary>
    /// Gets the last day a run may be due.
    /// </summary>
    public DateOnly? EndDate { get; } = endDate;

    /// <summary>
    /// Gets the next date a run is due.
    /// </summary>
    public DateOnly NextRunDate { get; private set; } = startDate;

    /// <summary>
    /// Gets the date of the last run.
    /// </summary>
    public DateOnly? LastRunDate { get; private set; }

    /// <summary>
    /// Gets a value indicating whether every run is reversed on the next day.
    /// </summary>
    public bool ReverseNextDay { get; } = reverseNextDay;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; private set; } = RecurringStatuses.Active;

    /// <summary>
    /// Gets the lines of the template as JSON.
    /// </summary>
    public string LinesJson { get; } = string.IsNullOrWhiteSpace(linesJson) ? "[]" : linesJson;

    /// <summary>
    /// Gets the number of months between two runs.
    /// </summary>
    public int MonthsBetweenRuns => RecurringStatuses.MonthsBetweenRuns(Frequency);

    /// <summary>
    /// Gets the lines of the template.
    /// </summary>
    public IReadOnlyList<RecurringJournalLine> Lines =>
        JsonSerializer.Deserialize<List<RecurringJournalLine>>(LinesJson, JsonSerializerOptions.Default) ?? [];

    /// <summary>
    /// Serializes the lines of a template.
    /// </summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The JSON.</returns>
    public static string SerializeLines(IReadOnlyList<RecurringJournalLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return JsonSerializer.Serialize(lines, JsonSerializerOptions.Default);
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Changes the status.
    /// </summary>
    /// <param name="status">The status: active, paused or ended.</param>
    /// <exception cref="ArgumentException">The status does not exist.</exception>
    public void ChangeStatus(string status)
    {
        if (!RecurringStatuses.All.Contains(status, StringComparer.Ordinal))
        {
            throw new ArgumentException("The recurring journal status does not exist.", nameof(status));
        }

        Status = status;
    }

    /// <summary>
    /// Moves the template to its next due date after a run, counted from the start date so that month ends do not drift, and ends it
    /// after its end date.
    /// </summary>
    /// <param name="runDate">The date of the run.</param>
    /// <param name="runsDone">The number of runs recorded, this one included.</param>
    public void Advance(DateOnly runDate, int runsDone)
    {
        var next = StartDate.AddMonths(runsDone * MonthsBetweenRuns);
        if (next <= runDate)
        {
            next = runDate.AddMonths(MonthsBetweenRuns);
        }

        LastRunDate = runDate;
        NextRunDate = next;
        if (EndDate is { } end && next > end)
        {
            Status = RecurringStatuses.Ended;
        }
    }

    private static string RequireFrequency(string frequency)
    {
        return RecurringStatuses.Frequencies.Contains(frequency, StringComparer.Ordinal)
            ? frequency
            : throw new ArgumentException("The frequency does not exist.", nameof(frequency));
    }
}
