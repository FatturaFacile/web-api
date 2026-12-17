// <copyright file="StartJobCardCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.JobCards;

/// <summary>Starts a job card on an operation of a released or running order.</summary>
/// <param name="store">The store.</param>
/// <param name="operations">The operations.</param>
/// <param name="cards">The cards.</param>
/// <param name="phases">The phases.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class StartJobCardCommandHandler(
    ProductionOrderStore store,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ManufacturingJobCard> cards,
    IRepository<ManufacturingMesPhase> phases,
    IDateTimeProvider clock,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<StartJobCardCommand, JobCardDto>
{
    /// <inheritdoc/>
    public Task<JobCardDto> Handle(StartJobCardCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobCardDto> HandleCoreAsync(StartJobCardCommand request, CancellationToken cancellationToken)
    {
        var operationId = request.ProductionOrderOperationId.Value!.Value;
        var operation = await operations.GetByIdAsync(operationId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.OperationNotFound();
        var order = await store.RequireOpenAsync(operation.ProductionOrderId, cancellationToken).ConfigureAwait(false);
        if (operation.IsSubcontracted || string.Equals(operation.Status, ProductionOrderOperation.Done, StringComparison.Ordinal))
        {
            throw ShopFloorErrors.OperationUnavailable(operation.Sequence);
        }

        if (await phases.AnyAsync(p => p.ProductionOrderOperationId == operationId && p.Status != Domain.Enums.MesPhaseStatus.Closed, cancellationToken).ConfigureAwait(false))
        {
            throw ShopFloorErrors.OpenPhase(operation.Sequence);
        }

        var now = clock.UtcNow;
        operation.Status = ProductionOrderOperation.Running;
        operation.StartedAt ??= now;
        operations.Update(operation);
        store.Touch(order);
        store.Save(order);

        var card = new ManufacturingJobCard
        {
            ExecutionNumber = ProductionAmounts.Number("JC", now),
            ProductionOrderId = order.Id,
            ProductionOrderOperationId = operation.Id,
            WorkCenterId = operation.WorkCenterId,
            OperatorId = request.OperatorId.Value,
            MachineId = request.MachineId.Value,
            StartedAt = now,
        };
        await cards.AddAsync(card, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<JobCardDto>(card);
    }
}
