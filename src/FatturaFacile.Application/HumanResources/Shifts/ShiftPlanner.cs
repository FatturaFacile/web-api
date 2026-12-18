// <copyright file="ShiftPlanner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>
/// Turns the sequences and their exceptions into draft shifts. Generating again replaces only what a previous generation drafted:
/// manual shifts and published shifts stay, and so does a day with an approved leave.
/// </summary>
/// <param name="assignments">The assignments.</param>
/// <param name="shifts">The shifts.</param>
/// <param name="sources">What a generation reads.</param>
/// <param name="calendar">The holiday calendar.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ShiftPlanner(IRepository<ShiftSequenceAssignment> assignments, IRepository<Shift> shifts, ShiftPlanSources sources, ShiftCalendar calendar, IUnitOfWork unitOfWork)
{
    /// <summary>Creates the draft shifts of a period.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="employeeIds">The employees to plan; every employee with an assignment when null.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of shifts created.</returns>
    public async Task<int> GenerateAsync(DateOnly from, DateOnly to, IReadOnlyList<Guid>? employeeIds, CancellationToken cancellationToken)
    {
        var running = await assignments.ListAsync(x => x.StartDate <= to && (x.EndDate == null || x.EndDate >= from), cancellationToken).ConfigureAwait(false);
        var found = running.Where(x => employeeIds?.Contains(x.EmployeeId) != false).ToList();
        var targets = employeeIds ?? [.. found.Select(x => x.EmployeeId).Distinct()];
        var inPeriod = await shifts.ListAsync(x => x.WorkDate >= from && x.WorkDate <= to, cancellationToken).ConfigureAwait(false);
        var planned = inPeriod.Where(x => targets.Contains(x.EmployeeId)).ToList();
        var drafts = planned.Where(IsGeneratedDraft).ToList();
        foreach (var draft in drafts)
        {
            shifts.Remove(draft);
        }

        if (drafts.Count > 0)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var context = await sources.LoadAsync(found, targets, [.. planned.Except(drafts)], (from, to), cancellationToken).ConfigureAwait(false);
        var created = 0;
        foreach (var assignment in found)
        {
            created += await GenerateAssignmentAsync(assignment, context, (from, to), cancellationToken).ConfigureAwait(false);
        }

        if (created > 0)
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return created;
    }

    private static bool IsGeneratedDraft(Shift shift) =>
        string.Equals(shift.Status, ShiftStatuses.Draft, StringComparison.Ordinal)
        && (string.Equals(shift.Source, ShiftSources.Sequence, StringComparison.Ordinal) || string.Equals(shift.Source, ShiftSources.Exception, StringComparison.Ordinal));

    /// <summary>Picks the most specific exception of a day: the employee, then the department, then the company.</summary>
    /// <param name="today">The exceptions of the day.</param>
    /// <param name="employee">The employee.</param>
    /// <returns>The exception, or null.</returns>
    private static ShiftException? ExceptionFor(IReadOnlyList<ShiftException> today, HrEmployeeRecord employee) =>
        today.FirstOrDefault(x => x.EmployeeId == employee.Id)
        ?? today.FirstOrDefault(x => x.EmployeeId is null && x.DepartmentId is not null && x.DepartmentId == employee.DepartmentId)
        ?? today.FirstOrDefault(x => x.EmployeeId is null && x.DepartmentId is null);

    private async Task<IReadOnlyDictionary<DateOnly, string>> HolidaysOfAsync(ShiftSequence sequence, HrEmployeeRecord employee, ShiftPlanContext context, (DateOnly First, DateOnly Last) days, CancellationToken cancellationToken)
    {
        if (!sequence.SkipHolidays || days.First > days.Last)
        {
            return new Dictionary<DateOnly, string>();
        }

        string? canton = null;
        if (employee.UserId is { } user)
        {
            canton = context.Cantons.GetValueOrDefault(user);
        }

        return await calendar.HolidaysAsync(canton, days.First, days.Last, cancellationToken).ConfigureAwait(false);
    }

    private async Task<int> GenerateAssignmentAsync(ShiftSequenceAssignment assignment, ShiftPlanContext context, (DateOnly From, DateOnly To) period, CancellationToken cancellationToken)
    {
        if (!context.Sequences.TryGetValue(assignment.ShiftSequenceId, out var sequence) || !context.Employees.TryGetValue(assignment.EmployeeId, out var employee) || !sequence.IsActive)
        {
            return 0;
        }

        var first = assignment.StartDate > period.From ? assignment.StartDate : period.From;
        var last = assignment.EndDate is { } end && end < period.To ? end : period.To;
        var steps = ShiftSteps.Read(sequence.Steps);
        var holidays = await HolidaysOfAsync(sequence, employee, context, (first, last), cancellationToken).ConfigureAwait(false);
        var created = 0;
        for (var day = first; day <= last; day = day.AddDays(1))
        {
            var elapsed = day.DayNumber - assignment.StartDate.DayNumber + assignment.OffsetDays;
            var step = ShiftPatternRules.StepIndex(sequence.Pattern, day, steps.Count, elapsed);
            var typeId = step is { } index ? steps[index] : null;
            var source = ShiftSources.Sequence;
            if (holidays.ContainsKey(day))
            {
                typeId = null;
            }

            var exception = ExceptionFor([.. context.Exceptions.Where(x => x.ExceptionDate == day)], employee);
            if (exception is not null)
            {
                typeId = exception.ShiftTypeId;
                source = ShiftSources.Exception;
            }

            if (typeId is not { } id || !context.Types.TryGetValue(id, out var type) || context.Leave.Contains((employee.Id, day)) || !context.Taken.Add((employee.Id, day, id)))
            {
                continue;
            }

            await shifts.AddAsync(ShiftPlacer.Fill(new Shift(), employee, type, day, source, exception?.Reason), cancellationToken).ConfigureAwait(false);
            created++;
        }

        return created;
    }
}
