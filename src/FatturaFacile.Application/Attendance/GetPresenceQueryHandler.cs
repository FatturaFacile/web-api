// <copyright file="GetPresenceQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Domain.Attendance;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Attendance;

/// <summary>
/// Handles <see cref="GetPresenceQuery"/>: the state of each employee is read from the last punch inside the longest plausible shift; an older
/// open shift is a forgotten clock out and counts as out.
/// </summary>
/// <param name="employees">The employees.</param>
/// <param name="events">The clock events.</param>
/// <param name="details">The attendance details.</param>
/// <param name="executor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed class GetPresenceQueryHandler(
    IRepository<Employee> employees,
    IRepository<ClockEvent> events,
    IRepository<AttClockDetail> details,
    IQueryExecutor executor,
    TimeProvider clock)
    : IRequestHandler<GetPresenceQuery, AttPresenceDto>
{
    /// <summary>The most employees the board shows.</summary>
    public const int MaximumEmployees = 500;

    /// <inheritdoc/>
    public Task<AttPresenceDto> Handle(GetPresenceQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AttPresenceDto> HandleCoreAsync(GetPresenceQuery request, CancellationToken cancellationToken)
    {
        var query = employees.Query().Where(e => e.TerminationDate == null && e.UserId != null);
        if (request.DepartmentId is { } department)
        {
            query = query.Where(e => e.DepartmentId == department);
        }

        var people = await executor.ToListAsync(query.OrderBy(e => e.FullName).ThenBy(e => e.Id).Take(MaximumEmployees), cancellationToken).ConfigureAwait(false);
        var users = people.Select(e => e.UserId).ToList();
        var now = clock.GetUtcNow().UtcDateTime;
        var since = now.AddMinutes(-AttendanceEvaluation.MaximumShiftMinutes);
        var recent = await events.ListAsync(e => users.Contains(e.UserId) && e.VoidedAt == null && e.OccurredAt >= since && e.OccurredAt <= now, cancellationToken).ConfigureAwait(false);
        var latest = recent.GroupBy(e => e.UserId).ToDictionary(g => g.Key, g => g.OrderByDescending(e => e.OccurredAt).ThenByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id).First());
        var latestIds = latest.Values.Select(e => e.Id).ToList();
        var detailed = (await details.ListAsync(d => latestIds.Contains(d.ClockEventId), cancellationToken).ConfigureAwait(false)).GroupBy(d => d.ClockEventId).ToDictionary(g => g.Key, g => g.First());

        var counts = new Dictionary<string, int>(StringComparer.Ordinal) { [AttPresenceStates.Working] = 0, [AttPresenceStates.Break] = 0, [AttPresenceStates.Out] = 0 };
        var rows = new List<AttPresenceEmployeeDto>();
        foreach (var employee in people)
        {
            var userId = employee.UserId!.Value;
            var last = latest.GetValueOrDefault(userId);
            var state = AttPresenceStates.Of(last?.EventType);
            counts[state]++;
            if (request.State is { } wanted && !string.Equals(wanted, state, StringComparison.Ordinal))
            {
                continue;
            }

            var open = last is not null && !string.Equals(state, AttPresenceStates.Out, StringComparison.Ordinal);
            var detail = open && detailed.TryGetValue(last!.Id, out var found) ? found : null;
            rows.Add(new AttPresenceEmployeeDto
            {
                EmployeeId = userId,
                FullName = employee.FullName,
                EmployeeNumber = employee.EmployeeNumber,
                DepartmentId = employee.DepartmentId,
                State = state,
                Since = open ? TimeClock.FormatUtc(last!.OccurredAt) : null,
                LastEventType = last is null ? null : AttPunchKinds.FromEventType(last.EventType),
                IsWithinGeofence = detail?.IsWithinGeofence,
                VirtualGeofenceSiteId = detail?.SiteId,
            });
        }

        return new AttPresenceDto
        {
            Employees = rows,
            Totals = new AttPresenceTotalsDto { Working = counts[AttPresenceStates.Working], Break = counts[AttPresenceStates.Break], Out = counts[AttPresenceStates.Out] },
        };
    }
}
