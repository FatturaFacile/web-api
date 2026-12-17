// <copyright file="GetMesBoardQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Lists the phases being worked at the work center and the open operations nobody took over.</summary>
/// <param name="centers">The centers.</param>
/// <param name="phases">The phases.</param>
/// <param name="operations">The operations.</param>
/// <param name="orders">The orders.</param>
/// <param name="views">The views.</param>
/// <param name="clock">The clock.</param>
public sealed class GetMesBoardQueryHandler(
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<ManufacturingMesPhase> phases,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ManufacturingProductionOrder> orders,
    MesPhaseViewFactory views,
    IDateTimeProvider clock) : IRequestHandler<GetMesBoardQuery, MesBoardDto>
{
    private const int Limit = 100;

    /// <inheritdoc/>
    public Task<MesBoardDto> Handle(GetMesBoardQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Shown(ManufacturingMesPhase phase, Guid? operatorId, HashSet<Guid> cancelled) =>
        phase.Status != MesPhaseStatus.Closed
        && !cancelled.Contains(phase.ProductionOrderId)
        && (operatorId is null || phase.OperatorId == operatorId);

    private async Task<MesBoardDto> HandleCoreAsync(GetMesBoardQuery request, CancellationToken cancellationToken)
    {
        var centerId = Guid.Parse(request.WorkCenterId!);
        var operatorId = Guid.TryParse(request.OperatorId, out var wanted) ? wanted : (Guid?)null;
        var center = (await centers.ListAsync(c => c.Id == centerId, cancellationToken).ConfigureAwait(false))[0];
        var onCenter = await phases.ListAsync(p => p.WorkCenterId == centerId, cancellationToken).ConfigureAwait(false);
        var orderIds = onCenter.Where(p => p.Status != MesPhaseStatus.Closed).Select(p => p.ProductionOrderId).Distinct().ToList();
        var cancelled = (await orders.ListAsync(o => orderIds.Contains(o.Id) && o.Status == ManufacturingProductionOrder.Cancelled, cancellationToken).ConfigureAwait(false))
            .Select(o => o.Id)
            .ToHashSet();
        var working = onCenter
            .Where(p => Shown(p, operatorId, cancelled))
            .OrderBy(p => p.TakenOverAt)
            .Take(Limit)
            .ToList();

        var taken = onCenter.Select(p => p.ProductionOrderOperationId).ToList();
        var open = (await orders.ListAsync(o => o.Status == ManufacturingProductionOrder.Released || o.Status == ManufacturingProductionOrder.InProgress, cancellationToken).ConfigureAwait(false))
            .Select(o => o.Id)
            .ToList();
        var waiting = await operations.ListAsync(
            o => o.WorkCenterId == centerId && !o.IsSubcontracted && o.Status != ProductionOrderOperation.Done,
            cancellationToken).ConfigureAwait(false);
        var untaken = waiting.Where(o => !taken.Contains(o.Id) && open.Contains(o.ProductionOrderId));

        return new()
        {
            ServerTime = clock.UtcNow,
            WorkCenter = new() { Id = center.Id, Code = center.WorkCenterCode, Name = center.Name },
            Phases = await views.ForPhasesAsync(working, cancellationToken).ConfigureAwait(false),
            Available = await views.ForOperationsAsync([.. untaken.OrderBy(o => o.ScheduledDate).ThenBy(o => o.Sequence).Take(Limit)], cancellationToken).ConfigureAwait(false),
        };
    }
}
