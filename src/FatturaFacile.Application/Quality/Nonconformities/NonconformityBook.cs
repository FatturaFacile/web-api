// <copyright file="NonconformityBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>The non-conformities of the active company: reading, the timeline, the ledger and the views.</summary>
/// <param name="records">The non-conformities.</param>
/// <param name="actions">The corrective and preventive actions.</param>
/// <param name="journal">The timeline and the ledger.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="mapper">The mapper.</param>
public sealed class NonconformityBook(
    IRepository<QualityNonconformity> records,
    IRepository<QualityCapaAction> actions,
    NonconformityJournal journal,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    ITenantCalendar calendar,
    IMapper mapper)
{
    /// <summary>Gets the timeline and the ledger.</summary>
    public NonconformityJournal Journal => journal;

    /// <summary>Gets the caller.</summary>
    public Guid? UserId => currentUser.UserId;

    /// <summary>Gets the current instant in UTC.</summary>
    public DateTime UtcNow => clock.UtcNow;

    /// <summary>Gets today in the calendar of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Today.</returns>
    public Task<DateOnly> TodayAsync(CancellationToken cancellationToken) => calendar.TodayAsync(cancellationToken);

    /// <summary>Gets a non-conformity or fails with 404.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The non-conformity found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">It does not exist.</exception>
    public async Task<QualityNonconformity> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await records.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.NotFound();

    /// <summary>Gets a non-conformity that can still change.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The open non-conformity.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">It is closed or cancelled.</exception>
    public async Task<QualityNonconformity> RequireOpenAsync(Guid id, CancellationToken cancellationToken)
    {
        var record = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return QualityVocabulary.OpenStatuses.Contains(record.Status, StringComparer.Ordinal) ? record : throw QualityErrors.Locked(record.Status);
    }

    /// <summary>Lists the actions of a non-conformity, by number.</summary>
    /// <param name="id">The non-conformity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The actions.</returns>
    public async Task<IReadOnlyList<QualityCapaAction>> ActionsAsync(Guid id, CancellationToken cancellationToken)
    {
        var found = await actions.ListAsync(a => a.NonconformityId == id, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(a => a.Number, StringComparer.Ordinal)];
    }

    /// <summary>Builds the view of a record.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="today">Today in the calendar of the company.</param>
    /// <returns>The view, without actions and events.</returns>
    public NonconformityDto Describe(QualityNonconformity record, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(record);
        return mapper.Map<NonconformityDto>(record) with
        {
            IsOverdue = record.DueDate < today && QualityVocabulary.OpenStatuses.Contains(record.Status, StringComparer.Ordinal),
        };
    }

    /// <summary>Builds the view of an action.</summary>
    /// <param name="action">The action.</param>
    /// <param name="today">Today in the calendar of the company.</param>
    /// <returns>The view.</returns>
    public CapaActionDto Describe(QualityCapaAction action, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(action);
        return mapper.Map<CapaActionDto>(action) with
        {
            IsOverdue = action.DueDate < today && QualityVocabulary.PendingActionStatuses.Contains(action.Status, StringComparer.Ordinal),
            IsVerificationOverdue = string.Equals(action.Status, "completed", StringComparison.Ordinal) && action.EffectivenessCheckDueDate < today,
        };
    }

    /// <summary>Builds the view of a record.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view, without actions and events.</returns>
    public async Task<NonconformityDto> DescribeAsync(QualityNonconformity record, CancellationToken cancellationToken) =>
        Describe(record, await calendar.TodayAsync(cancellationToken).ConfigureAwait(false));

    /// <summary>Numbers, adds and traces a new non-conformity, without saving.</summary>
    /// <param name="record">The non-conformity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RegisterAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return RegisterCoreAsync(record, cancellationToken);
    }

    private async Task RegisterCoreAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var stem = "NC-" + today.Year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await records.ListAsync(r => r.Number.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        record.Number = ReturnsNumbering.Following(stem, used.Select(r => r.Number));
        await records.AddAsync(record, cancellationToken).ConfigureAwait(false);

        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["source"] = record.Source, ["severity"] = record.Severity };
        await journal.LogAsync(record, "raised", details, from: null, record.Status, cancellationToken).ConfigureAwait(false);
        await journal.AuditAsync("QMS_NONCONFORMITY_RAISED", record, details, cancellationToken).ConfigureAwait(false);
    }
}
