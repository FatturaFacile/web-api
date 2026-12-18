// <copyright file="ConvertRpAllocationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="ConvertRpAllocationCommand"/>.</summary>
/// <param name="allocations">The allocations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="planner">The planner.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
public sealed class ConvertRpAllocationCommandHandler(
    IRepository<RpResourceAllocation> allocations,
    IUnitOfWork unitOfWork,
    RpPlanner planner,
    RpAllocationViews views,
    TimeProvider clock) : IRequestHandler<ConvertRpAllocationCommand, RpAllocationOutcomeDto>
{
    /// <inheritdoc/>
    public Task<RpAllocationOutcomeDto> Handle(ConvertRpAllocationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RpAllocationOutcomeDto> HandleCoreAsync(ConvertRpAllocationCommand request, CancellationToken cancellationToken)
    {
        var allocation = await allocations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RpErrors.AllocationNotFound();
        if (RpBookingTypes.IsCommitted(allocation.BookingType))
        {
            throw RpErrors.AlreadyHardCommitted();
        }

        var sentProject = request.ProjectId.Or(fallback: null);
        var projectId = sentProject ?? allocation.ProjectId;
        var wbsNodeId = request.WbsNodeId.Or(fallback: null) ?? (sentProject is null || sentProject == allocation.ProjectId ? allocation.WbsNodeId : null);
        await planner.AssertReferencesAsync(committed: true, projectId, wbsNodeId, opportunityId: null, cancellationToken).ConfigureAwait(false);
        allocation.BookingType = RpBookingTypes.HardCommitted;
        allocation.ProjectId = projectId;
        allocation.WbsNodeId = wbsNodeId;
        allocation.ConvertedToHardAt = clock.GetUtcNow().UtcDateTime;
        allocations.Update(allocation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await planner.SynchroniseAsync([allocation.EmployeeId], allocation.StartDate, allocation.EndDate, cancellationToken).ConfigureAwait(false);
        var overload = await planner.OverloadOfAsync(allocation.EmployeeId, allocation.StartDate, allocation.EndDate, cancellationToken).ConfigureAwait(false);
        return await views.OutcomeAsync([allocation.Id], overload, [], cancellationToken).ConfigureAwait(false);
    }
}
