// <copyright file="CreateCycleCountPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Handles <see cref="CreateCycleCountPlanCommand"/> (the legacy "CycleCountController::store").
/// </summary>
/// <param name="plans">The cycle count plans.</param>
/// <param name="access">The manager check.</param>
/// <param name="clock">The clock.</param>
public sealed class CreateCycleCountPlanCommandHandler(IRepository<CycleCountPlan> plans, InventoryManagerAccess access, IDateTimeProvider clock)
    : IRequestHandler<CreateCycleCountPlanCommand, CycleCountPlanDto>
{
    /// <inheritdoc/>
    public Task<CycleCountPlanDto> Handle(CreateCycleCountPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CycleCountPlanDto> HandleCoreAsync(CreateCycleCountPlanCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var plan = new CycleCountPlan(command.WarehouseId.Value!.Value, command.Name.Value!, command.IntervalDays.Value!.Value);
        plan.Configure(
            command.WarehouseZoneId.Value,
            command.AbcClass.Value,
            command.FreezesStock.Value ?? false,
            command.IsActive.Value ?? true,
            command.NextRunOn.Value ?? DateOnly.FromDateTime(clock.UtcNow));
        await plans.AddAsync(plan, cancellationToken).ConfigureAwait(false);
        return CycleCountPlanDto.From(plan);
    }
}
