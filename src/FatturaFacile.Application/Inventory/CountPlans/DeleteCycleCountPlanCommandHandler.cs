// <copyright file="DeleteCycleCountPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Handles <see cref="DeleteCycleCountPlanCommand"/> (the legacy "CycleCountController::destroy").
/// </summary>
/// <param name="plans">The cycle count plans.</param>
/// <param name="access">The manager check.</param>
public sealed class DeleteCycleCountPlanCommandHandler(IRepository<CycleCountPlan> plans, InventoryManagerAccess access)
    : IRequestHandler<DeleteCycleCountPlanCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteCycleCountPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteCycleCountPlanCommand command, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CycleCountPlan), command.Id);
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        plans.Remove(plan);
        return true;
    }
}
