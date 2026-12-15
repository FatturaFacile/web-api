// <copyright file="PickingWaveGenerator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.PickingWaves.Planning;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Creates a draft wave with its orders, routed tasks and stock holds (Laravel "WaveConsolidationService::generate").</summary>
/// <param name="waves">The waves.</param>
/// <param name="waveOrders">The waveOrders.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="holder">The holder.</param>
/// <param name="numbering">The numbering.</param>
/// <param name="staging">The staging.</param>
/// <param name="seater">The seater.</param>
/// <param name="writer">The writer.</param>
/// <param name="binReader">The binReader.</param>
/// <param name="guard">The guard.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one generation.")]
public sealed class PickingWaveGenerator(
    IRepository<PickingWave> waves,
    IRepository<PickingWaveOrder> waveOrders,
    IRepository<Warehouse> warehouses,
    PickingWaveOrderHolder holder,
    PickingWaveNumbering numbering,
    PickingStagingBinResolver staging,
    PickingCartSeater seater,
    PickingWaveContentWriter writer,
    PickBinReader binReader,
    PickingWaveGuard guard,
    IDateTimeProvider clock)
{
    /// <summary>Generates the wave.</summary>
    /// <param name="input">The rule, strategy and criteria.</param>
    /// <param name="command">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The wave.</returns>
    public Task<PickingWave> GenerateAsync(PickingWavePlanInput input, CreatePickingWaveCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(command);
        return GenerateCoreAsync(input, command, cancellationToken);
    }

    private async Task<PickingWave> GenerateCoreAsync(PickingWavePlanInput input, CreatePickingWaveCommand command, CancellationToken cancellationToken)
    {
        var criteria = input.Criteria;
        var warehouse = await warehouses.GetByIdAsync(criteria.WarehouseId, cancellationToken).ConfigureAwait(false)
            ?? throw WmsErrors.WarehouseNotFound();
        PickingCart? cart = null;
        if (string.Equals(input.Strategy, WmsPickingStrategies.Cluster, StringComparison.Ordinal))
        {
            cart = await seater.LoadFreeAsync(command.Filters.CartId.Value, warehouse.Id, cancellationToken).ConfigureAwait(false);
            criteria = criteria with { MaxOrders = Math.Min(criteria.MaxOrders ?? cart.SlotCount, cart.SlotCount) };
        }

        await guard.EnsureFreeAsync(criteria.SalesOrderIds.ToList(), cancellationToken).ConfigureAwait(false);
        var binId = await staging.ResolveAsync(warehouse.Id, command.StagingBinId, cancellationToken).ConfigureAwait(false);
        var held = await holder.HoldAsync(warehouse, criteria, cancellationToken).ConfigureAwait(false);
        if (held.Count == 0)
        {
            throw WmsErrors.PickingWaveNoEligibleOrders();
        }

        var number = await numbering.NextAsync(cancellationToken).ConfigureAwait(false);
        var wave = new PickingWave(warehouse.Id, number, input.Strategy, binId);
        wave.AssignCompany(warehouse.CompanyId);
        wave.PlannedFrom(input.Rule?.Id, criteria.CutoffTime is { } cutoff ? clock.UtcNow.Date + cutoff.ToTimeSpan() : null);
        wave.Describe(command.Notes, command.PlannedStartAt?.ToUniversalTime());
        wave.AssignOperator(command.AssignedUserId);
        wave.UseCart(cart?.Id);
        await waves.AddAsync(wave, cancellationToken).ConfigureAwait(false);

        var orders = held.Select((h, index) =>
        {
            var order = new PickingWaveOrder(wave.Id, h.Plan.SalesOrderId, index + 1, string.Create(CultureInfo.InvariantCulture, $"{number}-T{index + 1:D3}"));
            order.AssignCompany(warehouse.CompanyId);
            return order;
        }).ToList();
        var slots = cart is null
            ? new Dictionary<Guid, Guid>()
            : await seater.SeatAsync(cart, orders, cancellationToken).ConfigureAwait(false);
        foreach (var order in orders)
        {
            await waveOrders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        }

        var bins = await binReader.ReadAsync(held.SelectMany(h => h.Plan.Supply).Select(r => r.BinId).ToList(), cancellationToken).ConfigureAwait(false);
        var plan = PickPlanBuilder.Build(input.Strategy, held.Select(h => h.Plan).ToList(), bins, slots);
        await writer.WriteAsync(wave, plan, orders, cancellationToken).ConfigureAwait(false);
        wave.Sized(orders.Count, held.Sum(h => h.Units), held.Sum(h => h.WeightKg));
        wave.Routed(plan.TotalLines, plan.DistanceMeters, plan.BaselineMeters, plan.SavedPercent);
        return wave;
    }
}
