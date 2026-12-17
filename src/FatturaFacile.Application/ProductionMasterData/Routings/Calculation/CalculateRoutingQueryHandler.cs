// <copyright file="CalculateRoutingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionMasterData.WorkingCalendars;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Routings.Calculation;

/// <summary>Loads a routing and calculates the lot.</summary>
/// <param name="routings">The routings.</param>
/// <param name="centers">The work centers.</param>
/// <param name="components">The bill of materials lines.</param>
/// <param name="items">The items.</param>
/// <param name="machines">The machines.</param>
/// <param name="calendars">The working calendars.</param>
/// <param name="calendarStore">The calendar parts.</param>
/// <param name="reader">The reader.</param>
public sealed class CalculateRoutingQueryHandler(
    IRepository<ManufacturingRouting> routings,
    IRepository<ManufacturingWorkCenter> centers,
    IRepository<BillOfMaterialsComponent> components,
    IRepository<ManufacturingItem> items,
    IRepository<ManufacturingMachine> machines,
    IRepository<ManufacturingWorkingCalendar> calendars,
    WorkingCalendarStore calendarStore,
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

        var machineIds = operations.Select(o => o.MachineCenterId).ToList();
        var equipment = (await machines.ListAsync(m => machineIds.Contains(m.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(m => m.Id);
        var calendarIds = byCenter.Values.Select(c => c.WorkingCalendarId).ToList();
        var resolvers = new Dictionary<Guid, WorkingCalendarResolver>();
        foreach (var calendar in await calendars.ListAsync(c => calendarIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
        {
            resolvers[calendar.Id] = await calendarStore.ResolverAsync(calendar, cancellationToken).ConfigureAwait(false);
        }

        // A work center in use by an operation cannot be deleted, so every operation has one.
        var steps = operations.Select(o =>
        {
            var center = byCenter[o.WorkCenterId];
            return new RoutingStep(
                o,
                center,
                material[o.Id].Sum(),
                o.MachineCenterId is { } machineId ? equipment.GetValueOrDefault(machineId) : null,
                center.WorkingCalendarId is { } calendarId ? resolvers.GetValueOrDefault(calendarId) : null);
        }).ToList();
        return RoutingLeadTimeCalculator.Calculate(
            routing.Id,
            steps,
            request.Quantity.Value ?? 1m,
            request.IncludeOverlap.Value ?? true,
            request.StartDatetime.Value);
    }
}
