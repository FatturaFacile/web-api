// <copyright file="RebalanceRpAllocationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>
/// Handles <see cref="RebalanceRpAllocationCommand"/>: relieves an overloaded employee by moving work in time (shift), to a
/// colleague (reassign), by cutting an allocation in two (split) or by changing its length or intensity (resize).
/// </summary>
/// <param name="allocations">The allocations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="planner">The planner.</param>
/// <param name="views">The views.</param>
public sealed class RebalanceRpAllocationCommandHandler(
    IRepository<RpResourceAllocation> allocations,
    IUnitOfWork unitOfWork,
    RpPlanner planner,
    RpAllocationViews views) : IRequestHandler<RebalanceRpAllocationCommand, RpAllocationOutcomeDto>
{
    /// <inheritdoc/>
    public Task<RpAllocationOutcomeDto> Handle(RebalanceRpAllocationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RpAllocationOutcomeDto> HandleCoreAsync(RebalanceRpAllocationCommand request, CancellationToken cancellationToken)
    {
        var allocation = await allocations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RpErrors.AllocationNotFound();
        var employees = new List<Guid> { allocation.EmployeeId };
        var from = allocation.StartDate;
        var to = allocation.EndDate;
        IReadOnlyList<RpResourceAllocation> written = request.Strategy.Or(fallback: null) switch
        {
            RpRebalanceStrategies.Shift => [await ShiftAsync(allocation, request, cancellationToken).ConfigureAwait(false)],
            RpRebalanceStrategies.Reassign => [await ReassignAsync(allocation, request, cancellationToken).ConfigureAwait(false)],
            RpRebalanceStrategies.Resize => [await ResizeAsync(allocation, request, cancellationToken).ConfigureAwait(false)],
            _ => await SplitAsync(allocation, request, cancellationToken).ConfigureAwait(false),
        };
        allocations.Update(allocation);
        foreach (var row in written)
        {
            employees.Add(row.EmployeeId);
            from = row.StartDate < from ? row.StartDate : from;
            to = row.EndDate > to ? row.EndDate : to;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await planner.SynchroniseAsync(employees, from, to, cancellationToken).ConfigureAwait(false);
        var moved = written[^1];
        var overload = await planner.OverloadOfAsync(moved.EmployeeId, moved.StartDate, moved.EndDate, cancellationToken).ConfigureAwait(false);
        return await views.OutcomeAsync([.. written.Select(a => a.Id)], overload, [], cancellationToken).ConfigureAwait(false);
    }

    private Task<RpResourceAllocation> ShiftAsync(RpResourceAllocation allocation, RebalanceRpAllocationCommand request, CancellationToken cancellationToken)
    {
        var length = allocation.EndDate.DayNumber - allocation.StartDate.DayNumber;
        var start = request.StartDate.Or(fallback: null)
            ?? (request.ShiftDays.Or(fallback: null) is { } days ? allocation.StartDate.AddDays(days) : throw RpErrors.InvalidPeriod(startDate: null, endDate: null));
        return ApplyAsync(allocation, request.EmployeeId.Or(fallback: null) ?? allocation.EmployeeId, start, start.AddDays(length), allocation.AllocatedHoursPerDay, cancellationToken);
    }

    private Task<RpResourceAllocation> ReassignAsync(RpResourceAllocation allocation, RebalanceRpAllocationCommand request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId.Or(fallback: null) ?? throw RpErrors.EmployeeNotPlannable(Guid.Empty);
        return ApplyAsync(allocation, employeeId, allocation.StartDate, allocation.EndDate, allocation.AllocatedHoursPerDay, cancellationToken);
    }

    private Task<RpResourceAllocation> ResizeAsync(RpResourceAllocation allocation, RebalanceRpAllocationCommand request, CancellationToken cancellationToken) =>
        ApplyAsync(
            allocation,
            allocation.EmployeeId,
            request.StartDate.Or(fallback: null) ?? allocation.StartDate,
            request.EndDate.Or(fallback: null) ?? allocation.EndDate,
            request.AllocatedHoursPerDay.Or(fallback: null) ?? allocation.AllocatedHoursPerDay,
            cancellationToken);

    /// <summary>
    /// The first part keeps the employee, the dates before the split date and the hours; the second part starts on the split date
    /// and can go to a colleague, later in time (shift days) or at another intensity.
    /// </summary>
    /// <param name="allocation">The allocation to cut.</param>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The two parts.</returns>
    /// <exception cref="BusinessRuleViolationException">The split date is not inside the allocation.</exception>
    private async Task<List<RpResourceAllocation>> SplitAsync(RpResourceAllocation allocation, RebalanceRpAllocationCommand request, CancellationToken cancellationToken)
    {
        var splitDate = request.SplitDate.Or(fallback: null);
        if (splitDate is not { } split || split <= allocation.StartDate || split > allocation.EndDate)
        {
            throw RpErrors.InvalidPeriod(splitDate, endDate: null);
        }

        var shift = request.ShiftDays.Or(fallback: null) ?? 0;
        var secondEnd = allocation.EndDate;
        var hours = allocation.AllocatedHoursPerDay;
        var second = new RpResourceAllocation
        {
            ProjectId = allocation.ProjectId,
            WbsNodeId = allocation.WbsNodeId,
            EmployeeId = allocation.EmployeeId,
            RoleId = allocation.RoleId,
            BookingType = allocation.BookingType,
            IsBillable = allocation.IsBillable,
            CrmOpportunityId = allocation.CrmOpportunityId,
            Notes = allocation.Notes,
            ConvertedToHardAt = allocation.ConvertedToHardAt,
        };
        var first = await ApplyAsync(allocation, allocation.EmployeeId, allocation.StartDate, split.AddDays(-1), hours, cancellationToken).ConfigureAwait(false);
        var moved = await ApplyAsync(
            second,
            request.EmployeeId.Or(fallback: null) ?? allocation.EmployeeId,
            split.AddDays(shift),
            secondEnd.AddDays(shift),
            request.AllocatedHoursPerDay.Or(fallback: null) ?? hours,
            cancellationToken).ConfigureAwait(false);
        await allocations.AddAsync(moved, cancellationToken).ConfigureAwait(false);
        return [first, moved];
    }

    private async Task<RpResourceAllocation> ApplyAsync(
        RpResourceAllocation allocation,
        Guid employeeId,
        DateOnly start,
        DateOnly end,
        decimal hoursPerDay,
        CancellationToken cancellationToken)
    {
        RpPlanner.AssertPeriod(start, end);
        var resource = await planner.ResourceAsync(employeeId, start, cancellationToken).ConfigureAwait(false);
        var total = await planner.TotalHoursAsync(resource, start, end, hoursPerDay, cancellationToken).ConfigureAwait(false);
        allocation.EmployeeId = employeeId;
        allocation.StartDate = start;
        allocation.EndDate = end;
        allocation.AllocatedHoursPerDay = hoursPerDay;
        allocation.TotalAllocatedHours = total;
        return allocation;
    }
}
