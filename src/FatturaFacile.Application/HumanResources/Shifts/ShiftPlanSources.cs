// <copyright file="ShiftPlanSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Reads what a generation of the plan needs.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="employees">The personnel records.</param>
/// <param name="types">The shift types.</param>
/// <param name="exceptions">The exceptions.</param>
/// <param name="leave">The leave requests.</param>
/// <param name="profiles">The recording profiles.</param>
public sealed class ShiftPlanSources(
    IRepository<ShiftSequence> sequences,
    IRepository<HrEmployeeRecord> employees,
    IRepository<ShiftType> types,
    IRepository<ShiftException> exceptions,
    IRepository<LeaveRequest> leave,
    IRepository<TimeProfile> profiles)
{
    /// <summary>Reads the context of a generation.</summary>
    /// <param name="assigned">The assignments of the period.</param>
    /// <param name="targets">The employees the generation plans.</param>
    /// <param name="existing">The shifts of the targets that stay.</param>
    /// <param name="period">The first and the last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The context.</returns>
    public Task<ShiftPlanContext> LoadAsync(IReadOnlyList<ShiftSequenceAssignment> assigned, IReadOnlyList<Guid> targets, IReadOnlyList<Shift> existing, (DateOnly From, DateOnly To) period, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(assigned);
        ArgumentNullException.ThrowIfNull(targets);
        ArgumentNullException.ThrowIfNull(existing);
        return LoadCoreAsync(assigned, targets, existing, period, cancellationToken);
    }

    private async Task<ShiftPlanContext> LoadCoreAsync(IReadOnlyList<ShiftSequenceAssignment> assigned, IReadOnlyList<Guid> targets, IReadOnlyList<Shift> existing, (DateOnly From, DateOnly To) period, CancellationToken cancellationToken)
    {
        var (from, to) = period;
        var sequenceIds = assigned.Select(x => x.ShiftSequenceId).Distinct().ToList();
        var employeeIds = assigned.Select(x => x.EmployeeId).Distinct().ToList();
        var people = (await employees.ListAsync(x => employeeIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var userIds = people.Values.Where(x => x.UserId is not null).Select(x => x.UserId!.Value).ToList();
        var cantons = (await profiles.ListAsync(x => userIds.Contains(x.UserId), cancellationToken).ConfigureAwait(false)).GroupBy(x => x.UserId).ToDictionary(x => x.Key, x => x.First().Canton);
        var plans = (await sequences.ListAsync(x => sequenceIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var kinds = (await types.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var changes = await exceptions.ListAsync(x => x.ExceptionDate >= from && x.ExceptionDate <= to, cancellationToken).ConfigureAwait(false);
        var approved = await leave.ListAsync(x => x.Status == LeaveRequestStatuses.Approved && x.EndDate >= from && x.StartDate <= to, cancellationToken).ConfigureAwait(false);
        var days = new HashSet<(Guid Employee, DateOnly Day)>();
        foreach (var request in approved.Where(x => targets.Contains(x.EmployeeId)))
        {
            for (var day = request.StartDate; day <= request.EndDate; day = day.AddDays(1))
            {
                _ = days.Add((request.EmployeeId, day));
            }
        }

        return new ShiftPlanContext(people, cantons, plans, kinds, [.. changes], new HashSet<(Guid Employee, DateOnly Day, Guid Type)>(existing.Select(x => (x.EmployeeId, x.WorkDate, x.ShiftTypeId))), days);
    }
}
