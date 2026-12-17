// <copyright file="CalculateRoutingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>Loads a routing and calculates the lot.</summary>
/// <param name="routings">The routings.</param>
/// <param name="centers">The work centers.</param>
/// <param name="components">The bill of materials lines.</param>
/// <param name="items">The items.</param>
/// <param name="reader">The reader.</param>
public sealed class CalculateRoutingQueryHandler(
    IRepository<ManufacturingRouting> routings,
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<BillOfMaterialsComponent> components,
    IRepository<ManufacturingItem> items,
    RoutingReader reader) : IRequestHandler<CalculateRoutingQuery, RoutingCalculationDto>
{
    /// <inheritdoc/>
    public Task<RoutingCalculationDto> Handle(CalculateRoutingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RoutingCalculationDto> HandleCoreAsync(CalculateRoutingQuery request, CancellationToken cancellationToken)
    {
        var routing = await routings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.RoutingNotFound();
        var operations = await reader.ListOperationsAsync(routing.Id, cancellationToken).ConfigureAwait(false);
        if (operations.Count == 0)
        {
            throw MasterDataErrors.RoutingWithoutOperations();
        }

        var centerIds = operations.Select(o => o.WorkCenterId).Distinct().ToList();
        var byCenter = (await centers.ListAsync(c => centerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var links = await reader.ListLinksAsync([.. operations.Select(o => o.Id)], cancellationToken).ConfigureAwait(false);
        var lineIds = links.Select(l => l.BomComponentId).ToList();
        var lines = (await components.ListAsync(c => lineIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var itemIds = lines.Values.Select(l => l.ComponentItemId).Distinct().ToList();
        var costs = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id, i => i.StandardUnitCost);
        var material = links.ToLookup(
            l => l.OperationId,
            l => lines.TryGetValue(l.BomComponentId, out var line)
                ? line.QuantityPer * (1m + (line.ScrapPercentage / 100m)) * costs.GetValueOrDefault(line.ComponentItemId)
                : 0m);

        // A work center in use by an operation cannot be deleted, so every operation has one.
        var steps = operations.Select(o => new RoutingStep(o, byCenter[o.WorkCenterId], material[o.Id].Sum())).ToList();
        return RoutingLeadTimeCalculator.Calculate(
            routing.Id,
            steps,
            request.Quantity.Value ?? 1m,
            request.IncludeOverlap.Value ?? true,
            request.StartDatetime.Value);
    }
}
