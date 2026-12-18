// <copyright file="GetRpAllocationActualsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="GetRpAllocationActualsQuery"/>.</summary>
/// <param name="allocations">The allocations.</param>
/// <param name="employees">The employees.</param>
/// <param name="entries">The project timesheet entries.</param>
/// <param name="clock">The clock.</param>
public sealed class GetRpAllocationActualsQueryHandler(
    IRepository<RpResourceAllocation> allocations,
    IRepository<Employee> employees,
    IRepository<PrjTimeEntry> entries,
    TimeProvider clock) : IRequestHandler<GetRpAllocationActualsQuery, RpActualsDto>
{
    /// <inheritdoc/>
    public Task<RpActualsDto> Handle(GetRpAllocationActualsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Counts(PrjTimeEntry entry, Guid? node)
    {
        var rejected = string.Equals(entry.Status, PrjTimesheetVocabulary.EntryRejected, StringComparison.Ordinal)
            || string.Equals(entry.ApprovalStatus, PrjTimesheetVocabulary.Rejected, StringComparison.Ordinal);
        return !rejected && (node is null || entry.WbsNodeId == node || entry.TaskId == node);
    }

    private static bool IsApproved(PrjTimeEntry entry) =>
        string.Equals(entry.Status, PrjTimesheetVocabulary.EntryApproved, StringComparison.Ordinal)
        || string.Equals(entry.ApprovalStatus, PrjTimesheetVocabulary.Approved, StringComparison.Ordinal);

    private async Task<RpActualsDto> HandleCoreAsync(GetRpAllocationActualsQuery request, CancellationToken cancellationToken)
    {
        var allocation = await allocations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RpErrors.AllocationNotFound();
        var planned = allocation.TotalAllocatedHours;
        var today = DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime);
        var worked = allocation.ProjectId is { } projectId
            ? await WorkedAsync(allocation, projectId, cancellationToken).ConfigureAwait(false)
            : new Worked(0m, 0m, 0m);
        var elapsed = today < allocation.StartDate ? 0 : Math.Min(today.DayNumber, allocation.EndDate.DayNumber) - allocation.StartDate.DayNumber + 1;
        var span = allocation.EndDate.DayNumber - allocation.StartDate.DayNumber + 1;
        var expected = span > 0 ? RpSaturation.Round(planned * elapsed / span) : 0m;
        return new RpActualsDto
        {
            AllocationId = allocation.Id,
            EmployeeId = allocation.EmployeeId,
            ProjectId = allocation.ProjectId,
            WbsNodeId = allocation.WbsNodeId,
            BookingType = allocation.BookingType,
            StartDate = allocation.StartDate,
            EndDate = allocation.EndDate,
            PlannedHours = RpSaturation.Round(planned),
            ActualHours = worked.Total,
            ActualBillableHours = worked.Billable,
            ActualApprovedHours = worked.Approved,
            VarianceHours = RpSaturation.Round(worked.Total - planned),
            RemainingHours = RpSaturation.Round(Math.Max(planned - worked.Total, 0m)),
            ConsumedPercent = planned > 0m ? RpSaturation.Round(worked.Total / planned * 100m) : 0m,
            ExpectedHoursToDate = expected,
            BehindSchedule = expected > worked.Total + 0.005m,
            OverBudget = worked.Total > planned + 0.005m,
            AsOf = today,
        };
    }

    private async Task<Worked> WorkedAsync(RpResourceAllocation allocation, Guid projectId, CancellationToken cancellationToken)
    {
        var employee = await employees.GetByIdAsync(allocation.EmployeeId, cancellationToken).ConfigureAwait(false);
        if (employee?.UserId is not { } userId)
        {
            return new Worked(0m, 0m, 0m);
        }

        var start = allocation.StartDate;
        var end = allocation.EndDate;
        var node = allocation.WbsNodeId;
        var found = await entries.ListAsync(
            e => e.UserId == userId && e.ProjectId == projectId && e.WorkDate >= start && e.WorkDate <= end,
            cancellationToken).ConfigureAwait(false);
        var total = 0m;
        var billable = 0m;
        var approved = 0m;
        foreach (var entry in found.Where(e => Counts(e, node)))
        {
            var hours = entry.HoursWorked + entry.OvertimeHours;
            total += hours;
            billable += entry.IsBillable ? hours : 0m;
            approved += IsApproved(entry) ? hours : 0m;
        }

        return new Worked(RpSaturation.Round(total), RpSaturation.Round(billable), RpSaturation.Round(approved));
    }

    private readonly record struct Worked(decimal Total, decimal Billable, decimal Approved);
}
