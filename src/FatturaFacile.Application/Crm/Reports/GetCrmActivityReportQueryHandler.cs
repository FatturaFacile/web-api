// <copyright file="GetCrmActivityReportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>Handles <see cref="GetCrmActivityReportQuery"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="people">The people.</param>
/// <param name="clock">The clock.</param>
public sealed class GetCrmActivityReportQueryHandler(
    IRepository<CrmActivity> activities,
    IWorkflowPeopleDirectory people,
    IDateTimeProvider clock)
    : IRequestHandler<GetCrmActivityReportQuery, CrmActivityReportDto>
{
    /// <inheritdoc/>
    public Task<CrmActivityReportDto> Handle(GetCrmActivityReportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Completed(CrmActivity activity) => string.Equals(activity.Status, CrmActivityStatuses.Completed, StringComparison.Ordinal);

    private async Task<CrmActivityReportDto> HandleCoreAsync(GetCrmActivityReportQuery request, CancellationToken cancellationToken)
    {
        var assignee = request.AssignedUserId;
        var all = await activities.ListAsync(a => assignee == null || a.AssignedUserId == assignee, cancellationToken).ConfigureAwait(false);
        var from = request.From?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var to = request.To?.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var rows = all.Where(a =>
        {
            var when = a.DueDate ?? a.CreatedAt;
            return (from is null || when >= from) && (to is null || when < to);
        }).ToList();
        var now = clock.UtcNow;
        string[] open = [CrmActivityStatuses.Pending, CrmActivityStatuses.InProgress];
        bool Overdue(CrmActivity a) => open.Contains(a.Status, StringComparer.Ordinal) && a.DueDate < now;
        var ids = rows.Where(a => a.AssignedUserId is not null).Select(a => a.AssignedUserId!.Value).Distinct().ToList();
        var names = await people.NamesAsync(ids, cancellationToken).ConfigureAwait(false);
        var completed = rows.Count(Completed);
        var byAssignee = rows
            .GroupBy(a => a.AssignedUserId)
            .Select(g => new CrmAssigneeActivityDto(g.Key, g.Key is { } id && names.TryGetValue(id, out var name) ? name : null, g.Count(), g.Count(Completed), g.Count(Overdue)))
            .OrderByDescending(r => r.Total)
            .ToList();
        return new CrmActivityReportDto(
            rows.Count,
            completed,
            rows.Count(Overdue),
            rows.Count == 0 ? 0m : Math.Round(completed * 100m / rows.Count, 2, MidpointRounding.ToEven),
            rows.GroupBy(a => a.Status, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
            rows.GroupBy(a => a.Type, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal),
            byAssignee);
    }
}
