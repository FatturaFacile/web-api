// <copyright file="RunCycleCountPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// Handles <see cref="RunCycleCountPlanCommand"/> (the legacy "CycleCountController::run"). A plan that is inactive, whose previous
/// count is still open or that has no item in scope is a 422.
/// </summary>
/// <param name="plans">The cycle count plans.</param>
/// <param name="runner">The plan runner.</param>
public sealed class RunCycleCountPlanCommandHandler(IRepository<CycleCountPlan> plans, CycleCountPlanRunner runner)
    : IRequestHandler<RunCycleCountPlanCommand, InventoryCountSessionDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountSessionDto> Handle(RunCycleCountPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryCountSessionDto> HandleCoreAsync(RunCycleCountPlanCommand command, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(CycleCountPlan), command.Id);
        return await runner.RunAsync(plan, cancellationToken).ConfigureAwait(false);
    }
}
