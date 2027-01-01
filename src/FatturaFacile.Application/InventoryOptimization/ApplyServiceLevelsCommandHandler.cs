// <copyright file="ApplyServiceLevelsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The apply service levels command handler.</summary>
/// <param name="store">The store.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class ApplyServiceLevelsCommandHandler(
    OptimizationPolicyStore store,
    IRepository<Warehouse> warehouses,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock) : IRequestHandler<ApplyServiceLevelsCommand, PolicyDto>
{
    /// <summary>Runs the handle operation.</summary>
    /// <param name="request">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<PolicyDto> Handle(ApplyServiceLevelsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PolicyDto> HandleCoreAsync(ApplyServiceLevelsCommand request, CancellationToken cancellationToken)
    {
        if (request.WarehouseId is { } id && !await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw OptimizationErrors.Rule("warehouse_unknown");
        }

        var (policy, isNew) = await store.ForUpdateAsync(request.WarehouseId, cancellationToken).ConfigureAwait(false);
        policy.ServiceLevels = OptimizationPolicyStore.Merge(policy, request.ServiceLevels!);
        if (isNew)
        {
            policy.CreatedAt = clock.UtcNow;
        }

        await store.StageAsync(policy, isNew, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OptimizationViews.Policy(policy);
    }
}
