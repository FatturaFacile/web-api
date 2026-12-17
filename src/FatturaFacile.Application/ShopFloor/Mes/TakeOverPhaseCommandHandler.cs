// <copyright file="TakeOverPhaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Takes an operation over.</summary>
/// <param name="runner">The runner.</param>
/// <param name="phases">The phases.</param>
/// <param name="jobCards">The jobCards.</param>
/// <param name="operations">The operations.</param>
/// <param name="routingOperations">The routingOperations.</param>
/// <param name="store">The store.</param>
public sealed class TakeOverPhaseCommandHandler(
    MesPhaseRunner runner,
    IRepository<ManufacturingMesPhase> phases,
    IRepository<ManufacturingJobCard> jobCards,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ManufacturingOperation> routingOperations,
    ProductionOrderStore store) : IRequestHandler<TakeOverPhaseCommand, MesPhaseDto>
{
    /// <inheritdoc/>
    public Task<MesPhaseDto> Handle(TakeOverPhaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<MesPhaseDto> HandleCoreAsync(TakeOverPhaseCommand request, CancellationToken cancellationToken) =>
        runner.RunAsync(request, MesAction.TakeOver, () => ApplyAsync(request, cancellationToken), cancellationToken);

    private async Task<ManufacturingMesPhase> ApplyAsync(TakeOverPhaseCommand request, CancellationToken cancellationToken)
    {
        var operationId = request.ProductionOrderOperationId.Value!.Value;
        var operation = await operations.GetByIdAsync(operationId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.OperationNotFound();
        var existing = await phases.ListAsync(p => p.ProductionOrderOperationId == operationId, cancellationToken).ConfigureAwait(false);
        if (existing.Count == 0)
        {
            return await CreateAsync(request, operation, cancellationToken).ConfigureAwait(false);
        }

        var phase = await runner.RequireAsync(request, existing[0].Id, MesAction.TakeOver, cancellationToken).ConfigureAwait(false);
        _ = await runner.EffectiveAtAsync(request, phase, cancellationToken).ConfigureAwait(false);
        phase.OperatorId = request.OperatorId.Value;
        phase.MachineId = request.MachineId.Value ?? phase.MachineId;
        runner.Save(phase);
        return phase;
    }

    private async Task<ManufacturingMesPhase> CreateAsync(TakeOverPhaseCommand request, ProductionOrderOperation operation, CancellationToken cancellationToken)
    {
        var order = await store.RequireOpenAsync(operation.ProductionOrderId, cancellationToken).ConfigureAwait(false);
        if (operation.IsSubcontracted || string.Equals(operation.Status, ProductionOrderOperation.Done, StringComparison.Ordinal))
        {
            throw ShopFloorErrors.OperationUnavailable(operation.Sequence);
        }

        var operationId = operation.Id;
        if (await jobCards.AnyAsync(c => c.ProductionOrderOperationId == operationId && c.Status == ManufacturingJobCard.Active, cancellationToken).ConfigureAwait(false))
        {
            throw ShopFloorErrors.ActiveJobCard(operation.Sequence);
        }

        var at = await runner.EffectiveAtAsync(request, phase: null, cancellationToken).ConfigureAwait(false);
        operation.Status = ProductionOrderOperation.Running;
        operation.StartedAt ??= at;
        operations.Update(operation);
        store.Touch(order);
        store.Save(order);

        var routed = operation.OperationId is { } routedId
            ? await routingOperations.GetByIdAsync(routedId, cancellationToken).ConfigureAwait(false)
            : null;
        var phase = new ManufacturingMesPhase
        {
            ProductionOrderId = order.Id,
            ProductionOrderOperationId = operation.Id,
            WorkCenterId = operation.WorkCenterId,
            MachineId = request.MachineId.Value ?? routed?.MachineCenterId,
            OperatorId = request.OperatorId.Value,
            Status = MesPhaseStatus.Assigned,
            MachineMode = MesMachineMode.Attended,
            Version = 1,
            TakenOverAt = at,
        };
        await phases.AddAsync(phase, cancellationToken).ConfigureAwait(false);
        return phase;
    }
}
