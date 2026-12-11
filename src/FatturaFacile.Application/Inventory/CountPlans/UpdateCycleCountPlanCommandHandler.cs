// <copyright file="UpdateCycleCountPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Handles <see cref="UpdateCycleCountPlanCommand"/> (the legacy "CycleCountController::update").
/// </summary>
/// <param name="plans">The cycle count plans.</param>
/// <param name="access">The manager check.</param>
public sealed class UpdateCycleCountPlanCommandHandler(IRepository<CycleCountPlan> plans, InventoryManagerAccess access)
    : IRequestHandler<UpdateCycleCountPlanCommand, CycleCountPlanDto>
{
    /// <inheritdoc/>
    public Task<CycleCountPlanDto> Handle(UpdateCycleCountPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CycleCountPlanDto> HandleCoreAsync(UpdateCycleCountPlanCommand command, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CycleCountPlan), command.Id);
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        plan.Revise(command.WarehouseId.Or(plan.WarehouseId) ?? plan.WarehouseId, command.Name.Or(plan.Name) ?? plan.Name, command.IntervalDays.Or(plan.IntervalDays) ?? plan.IntervalDays);
        plan.Configure(
            command.WarehouseZoneId.Or(plan.WarehouseZoneId),
            command.AbcClass.Or(plan.AbcClass),
            command.FreezesStock.Or(plan.FreezesStock) ?? plan.FreezesStock,
            command.IsActive.Or(plan.IsActive) ?? plan.IsActive,
            command.NextRunOn.Or(plan.NextRunOn));
        plans.Update(plan);
        return CycleCountPlanDto.From(plan);
    }
}
