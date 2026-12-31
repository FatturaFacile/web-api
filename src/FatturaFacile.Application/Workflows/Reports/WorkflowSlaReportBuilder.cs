// <copyright file="WorkflowSlaReportBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Workflows.Instances;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Workflows.Reports;

/// <summary>
/// Of the steps opened in a period, how many were decided inside their limit, how many late or never, and how many wait past
/// it. Skipped and cancelled steps were never really due. Owners and administrators only.
/// </summary>
/// <param name="steps">The steps.</param>
/// <param name="instances">The instances.</param>
/// <param name="definitions">The definitions, deleted ones included.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="people">The members.</param>
/// <param name="caller">The caller.</param>
/// <param name="clock">The clock.</param>
public sealed class WorkflowSlaReportBuilder(
    IRepository<WorkflowInstanceStep> steps,
    IRepository<WorkflowInstance> instances,
    IWorkflowDefinitionHistory definitions,
    IRepository<WorkflowNode> nodes,
    IWorkflowPeopleDirectory people,
    WorkflowCaller caller,
    IDateTimeProvider clock)
{
    private const int DefaultDays = 30;

    private const int MaxDays = 366;

    private static readonly string[] Decided =
    [
        WorkflowStepStatuses.Approved, WorkflowStepStatuses.Rejected, WorkflowStepStatuses.Abstained, WorkflowStepStatuses.ChangesRequested,
    ];

    /// <summary>The report of a period; by default the last thirty days.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    /// <exception cref="ForbiddenAccessException">The caller is not an owner or administrator.</exception>
    /// <exception cref="RequestValidationException">The period is reversed or too long.</exception>
    public async Task<WorkflowSlaReportDto> BuildAsync(DateOnly? from, DateOnly? to, CancellationToken cancellationToken)
    {
        var role = await caller.RoleAsync(cancellationToken).ConfigureAwait(false);
        if (role is not ("owner" or "admin"))
        {
            throw WorkflowErrors.SlaForbidden();
        }

        var now = clock.UtcNow;
        var last = to ?? DateOnly.FromDateTime(now);
        var first = from ?? last.AddDays(-DefaultDays);
        if (last < first)
        {
            throw RequestValidationException.ForField(nameof(to), $"The {nameof(to)} field must be a date after or equal to {nameof(from)}.");
        }

        if (last.DayNumber - first.DayNumber > MaxDays)
        {
            throw RequestValidationException.ForField(nameof(to), "The period cannot be longer than 366 days.");
        }

        var start = first.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        var end = last.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
        string[] counted = [.. Decided, WorkflowStepStatuses.TimedOut, WorkflowStepStatuses.Pending];
        var rows = await steps
            .ListAsync(s => s.CreatedAt >= start && s.CreatedAt < end && counted.Contains(s.Status), cancellationToken)
            .ConfigureAwait(false);

        List<Guid> instanceIds = [.. rows.Select(s => s.WorkflowInstanceId).Distinct()];
        var runs = await instances.ListAsync(i => instanceIds.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var definitionOf = runs.ToDictionary(i => i.Id, i => i.WorkflowDefinitionId);
        var found = await definitions
            .ListIncludingDeletedAsync([.. definitionOf.Values.Distinct()], cancellationToken)
            .ConfigureAwait(false);
        var byId = found.ToDictionary(d => d.Id);
        List<Guid> nodeIds = [.. rows.Select(s => s.WorkflowNodeId).Distinct()];
        var nodeNames = (await nodes.ListAsync(n => nodeIds.Contains(n.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(n => n.Id, n => n.Name);
        var names = await people
            .NamesAsync([.. rows.Where(s => s.AssignedUserId != null).Select(s => s.AssignedUserId!.Value).Distinct()], cancellationToken)
            .ConfigureAwait(false);

        var definitionRows = rows
            .GroupBy(s => byId.GetValueOrDefault(definitionOf.GetValueOrDefault(s.WorkflowInstanceId)) is { } d ? (d.Code, d.Name) : (string.Empty, string.Empty))
            .OrderBy(g => g.Key.Item1, StringComparer.Ordinal)
            .Select(g =>
            {
                var figures = Figures([.. g], now);
                return new WorkflowSlaDefinitionDto
                {
                    DefinitionCode = g.Key.Item1,
                    DefinitionName = g.Key.Item2,
                    Steps = figures.Steps,
                    DecidedOnTime = figures.DecidedOnTime,
                    DecidedLate = figures.DecidedLate,
                    TimedOut = figures.TimedOut,
                    PendingOverdue = figures.PendingOverdue,
                    PendingOnTrack = figures.PendingOnTrack,
                    Escalated = figures.Escalated,
                    Breached = figures.Breached,
                    BreachRatePercent = figures.BreachRatePercent,
                    AvgHoursToDecide = figures.AvgHoursToDecide,
                };
            })
            .ToList();
        var byNode = rows
            .GroupBy(s => s.WorkflowNodeId)
            .Select(g => new WorkflowSlaNodeDto(g.Key, nodeNames.GetValueOrDefault(g.Key, string.Empty), g.Count(), Overdue(g, now), Open(g), Average(g)))
            .OrderBy(n => n.NodeName, StringComparer.Ordinal)
            .ToList();
        var byApprover = rows
            .Where(s => s.AssignedUserId != null)
            .GroupBy(s => s.AssignedUserId!.Value)
            .Select(g => new WorkflowSlaApproverDto(g.Key, names.GetValueOrDefault(g.Key, string.Empty), g.Count(), Overdue(g, now), Open(g), Average(g)))
            .OrderBy(a => a.ApproverName, StringComparer.Ordinal)
            .ToList();

        return new WorkflowSlaReportDto
        {
            Period = new WorkflowSlaPeriodDto(first, last),
            Totals = Figures([.. rows], now),
            ByDefinition = definitionRows,
            ByNode = byNode,
            ByApprover = byApprover,
            Bottlenecks = [.. byNode.Where(n => n.AvgHoursToDecide != null).OrderByDescending(n => n.AvgHoursToDecide).Take(5)],
        };
    }

    private static bool IsDecided(WorkflowInstanceStep step) => Decided.Contains(step.Status, StringComparer.Ordinal);

    private static bool IsPending(WorkflowInstanceStep step) => string.Equals(step.Status, WorkflowStepStatuses.Pending, StringComparison.Ordinal);

    private static int Open(IEnumerable<WorkflowInstanceStep> group) => group.Count(IsPending);

    private static int Overdue(IEnumerable<WorkflowInstanceStep> group, DateTime now) => group.Count(s => IsPending(s) && s.DueAt < now);

    private static decimal? Average(IEnumerable<WorkflowInstanceStep> group)
    {
        List<double> hours =
        [
            .. group.Where(s => IsDecided(s) && s.CompletedAt != null && s.CreatedAt != null)
                .Select(s => (s.CompletedAt!.Value - s.CreatedAt!.Value).TotalHours),
        ];
        return hours.Count == 0 ? null : decimal.Round((decimal)hours.Average(), 2, MidpointRounding.AwayFromZero);
    }

    private static WorkflowSlaFiguresDto Figures(IReadOnlyList<WorkflowInstanceStep> group, DateTime now)
    {
        var late = group.Count(s => IsDecided(s) && s.CompletedAt > s.DueAt);
        var timedOut = group.Count(s => string.Equals(s.Status, WorkflowStepStatuses.TimedOut, StringComparison.Ordinal));
        var overdue = Overdue(group, now);
        var breached = late + timedOut + overdue;
        return new WorkflowSlaFiguresDto
        {
            Steps = group.Count,
            DecidedOnTime = group.Count(IsDecided) - late,
            DecidedLate = late,
            TimedOut = timedOut,
            PendingOverdue = overdue,
            PendingOnTrack = Open(group) - overdue,
            Escalated = group.Count(s => s.EscalatedAt != null),
            Breached = breached,
            BreachRatePercent = group.Count == 0 ? null : decimal.Round(breached * 100m / group.Count, 2, MidpointRounding.AwayFromZero),
            AvgHoursToDecide = Average(group),
        };
    }
}
