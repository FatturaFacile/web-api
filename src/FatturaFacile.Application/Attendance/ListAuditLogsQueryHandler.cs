// <copyright file="ListAuditLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Handles <see cref="ListAuditLogsQuery"/>. The log is the tamper-evident working time history of human resources restricted to the
/// punches, the daily entries and the correction requests, so there is one chain to verify and nothing is duplicated.
/// </summary>
/// <param name="actors">The caller.</param>
/// <param name="history">The history.</param>
/// <param name="directory">The employees.</param>
/// <param name="gridQuery">The grid executor.</param>
public sealed class ListAuditLogsQueryHandler(TimeActors actors, IRepository<TimeAuditRecord> history, AttendanceDirectory directory, IGridQuery gridQuery)
    : IRequestHandler<ListAuditLogsQuery, GridResult<AttAuditLogDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AttAuditLogDto>> Handle(ListAuditLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AttAuditLogDto>> HandleCoreAsync(ListAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var manager = await actors.IsManagerAsync(cancellationToken).ConfigureAwait(false);
        var person = manager ? request.EmployeeId : actors.RequireUserId();
        var kinds = AttAuditActions.EntityTypes.ToList();
        var query = history.Query().Where(h => kinds.Contains(h.EntityType));
        if (person is { } user)
        {
            query = query.Where(h => h.UserId == user);
        }

        if (request.TimeEntryId is { } entry)
        {
            query = query.Where(h => h.EntityId == entry);
        }

        if (request.Action is { } action)
        {
            var records = AttAuditActions.ToRecords(action).ToList();
            query = query.Where(h => records.Contains(h.Action));
        }

        if (request.From is { } from)
        {
            var start = TimeClock.StartOfDayUtc(from);
            query = query.Where(h => h.OccurredAt >= start);
        }

        if (request.To is { } to)
        {
            var end = TimeClock.StartOfDayUtc(to.AddDays(1));
            query = query.Where(h => h.OccurredAt < end);
        }

        var result = await gridQuery.ExecuteAsync(query.OrderByDescending(h => h.OccurredAt).ThenByDescending(h => h.Id), AttListing.AuditLogs, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        List<Guid> people = result.Page is { } current ? [.. current.Items.Where(h => h.UserId is not null).Select(h => h.UserId!.Value).Distinct()] : [];
        var summaries = await directory.SummariesAsync(people, cancellationToken).ConfigureAwait(false);
        return result.Map(h => AttendanceViews.Audit(h) with { Employee = h.UserId is { } id ? summaries.GetValueOrDefault(id) : null });
    }
}
