// <copyright file="CreateRpAllocationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="CreateRpAllocationCommand"/>.</summary>
/// <param name="allocations">The allocations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="planner">The planner.</param>
/// <param name="skills">The skill compliance.</param>
/// <param name="views">The views.</param>
public sealed class CreateRpAllocationCommandHandler(
    IRepository<RpResourceAllocation> allocations,
    IUnitOfWork unitOfWork,
    RpPlanner planner,
    RpSkillCompliance skills,
    RpAllocationViews views) : IRequestHandler<CreateRpAllocationCommand, RpAllocationOutcomeDto>
{
    /// <inheritdoc/>
    public Task<RpAllocationOutcomeDto> Handle(CreateRpAllocationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RpAllocationOutcomeDto> HandleCoreAsync(CreateRpAllocationCommand request, CancellationToken cancellationToken)
    {
        var employeeId = request.EmployeeId.Or(fallback: null)!.Value;
        var start = request.StartDate.Or(fallback: null)!.Value;
        var end = request.EndDate.Or(fallback: null)!.Value;
        var hoursPerDay = request.AllocatedHoursPerDay.Or(fallback: null)!.Value;
        var bookingType = request.BookingType.Or(fallback: null)!;
        var committed = RpBookingTypes.IsCommitted(bookingType);
        var billable = request.IsBillable.Or(fallback: null) ?? true;
        var projectId = request.ProjectId.Or(fallback: null);
        var wbsNodeId = request.WbsNodeId.Or(fallback: null);
        var opportunityId = request.CrmOpportunityId.Or(fallback: null);

        RpPlanner.AssertPeriod(start, end);
        var resource = await planner.ResourceAsync(employeeId, start, cancellationToken).ConfigureAwait(false);
        await planner.AssertReferencesAsync(committed, projectId, wbsNodeId, opportunityId, cancellationToken).ConfigureAwait(false);
        var total = await planner.TotalHoursAsync(resource, start, end, hoursPerDay, cancellationToken).ConfigureAwait(false);
        if (!(request.AllowOverload.Or(fallback: null) ?? true))
        {
            var simulated = await planner.SimulateAsync(resource, new RpPlannedBooking(employeeId, start, end, hoursPerDay, committed, billable), cancellationToken).ConfigureAwait(false);
            if (simulated.IsOverloaded)
            {
                throw RpErrors.Overload(employeeId, simulated.PeakLoadPercent);
            }
        }

        var allocation = new RpResourceAllocation
        {
            ProjectId = projectId,
            WbsNodeId = wbsNodeId,
            EmployeeId = employeeId,
            RoleId = request.RoleId.Or(fallback: null),
            BookingType = bookingType,
            StartDate = start,
            EndDate = end,
            AllocatedHoursPerDay = hoursPerDay,
            TotalAllocatedHours = total,
            IsBillable = billable,
            CrmOpportunityId = opportunityId,
            Notes = request.Notes.Or(fallback: null),
        };
        await allocations.AddAsync(allocation, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await planner.SynchroniseAsync([employeeId], start, end, cancellationToken).ConfigureAwait(false);
        var overload = await planner.OverloadOfAsync(employeeId, start, end, cancellationToken).ConfigureAwait(false);
        var skillIds = ClmValidation.ParseUuids(request.RequiredSkillIds.Or(fallback: null));
        var warnings = await skills.WarningsAsync(employeeId, skillIds, end, cancellationToken).ConfigureAwait(false);
        return await views.OutcomeAsync([allocation.Id], overload, warnings, cancellationToken).ConfigureAwait(false);
    }
}
