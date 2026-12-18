// <copyright file="DeleteRpAllocationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ResourceCapacity;
using MediatR;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Handles <see cref="DeleteRpAllocationCommand"/>.</summary>
/// <param name="allocations">The allocations.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="planner">The planner.</param>
public sealed class DeleteRpAllocationCommandHandler(
    IRepository<RpResourceAllocation> allocations,
    IUnitOfWork unitOfWork,
    RpPlanner planner) : IRequestHandler<DeleteRpAllocationCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteRpAllocationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteRpAllocationCommand request, CancellationToken cancellationToken)
    {
        var allocation = await allocations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RpErrors.AllocationNotFound();
        var employeeId = allocation.EmployeeId;
        var start = allocation.StartDate;
        var end = allocation.EndDate;
        allocations.Remove(allocation);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await planner.SynchroniseAsync([employeeId], start, end, cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
