// <copyright file="ConsumeMaterialCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ShopFloor.Mes;

/// <summary>Registers a consumed lot: the stock issue and the lot genealogy follow.</summary>
/// <param name="runner">The runner.</param>
/// <param name="store">The store.</param>
/// <param name="issuer">The issuer.</param>
/// <param name="consumer">The consumer.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="operations">The operations.</param>
/// <param name="lines">The lines.</param>
/// <param name="items">The items.</param>
/// <param name="lots">The lots.</param>
/// <param name="consumptions">The consumptions.</param>
/// <param name="clock">The clock.</param>
public sealed class ConsumeMaterialCommandHandler(
    MesPhaseRunner runner,
    ProductionOrderStore store,
    ProductionStockIssuer issuer,
    ProductionMaterialConsumer consumer,
    ProductionLedger ledger,
    IRepository<ProductionOrderOperation> operations,
    IRepository<ProductionOrderLine> lines,
    IRepository<ManufacturingItem> items,
    IRepository<StockLot> lots,
    IRepository<ManufacturingMesConsumption> consumptions,
    IDateTimeProvider clock) : IRequestHandler<ConsumeMaterialCommand, MesPhaseDto>
{
    /// <inheritdoc/>
    public Task<MesPhaseDto> Handle(ConsumeMaterialCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? LotCode(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return null;
        }

        var value = raw.Trim().ToUpperInvariant();
        return value.Length <= 64 && char.IsAsciiLetterOrDigit(value[0]) && value.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-' or '/')
            ? value
            : throw ShopFloorErrors.LotInvalid(raw);
    }

    private Task<MesPhaseDto> HandleCoreAsync(ConsumeMaterialCommand request, CancellationToken cancellationToken) =>
        runner.RunAsync(request, MesAction.ConsumeMaterial, () => ApplyAsync(request, cancellationToken), cancellationToken);

    private async Task<ManufacturingMesPhase> ApplyAsync(ConsumeMaterialCommand request, CancellationToken cancellationToken)
    {
        var code = LotCode(request.LotCode.Value);
        var phase = await runner.RequireAsync(request, request.Id, MesAction.ConsumeMaterial, cancellationToken).ConfigureAwait(false);
        var at = await runner.EffectiveAtAsync(request, phase, cancellationToken).ConfigureAwait(false);
        var order = await store.RequireOpenAsync(phase.ProductionOrderId, cancellationToken).ConfigureAwait(false);
        var line = await ComponentLineAsync(phase, request.MfgItemId.Value!.Value, cancellationToken).ConfigureAwait(false);
        var item = await items.GetByIdAsync(line.ItemId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.ForeignLine();
        var lotId = await LotAsync(item, code, cancellationToken).ConfigureAwait(false);
        var quantity = ProductionAmounts.Quantity(request.Quantity.Value!.Value);
        var open = Math.Max(0m, line.RequiredQuantity - line.ConsumedQuantity);
        if (quantity > open && request.OverConsumptionConfirmed.Value != true)
        {
            throw ShopFloorErrors.OverConsumption(open.ToString("0.0000", CultureInfo.InvariantCulture), item.ItemCode);
        }

        var date = DateOnly.FromDateTime(clock.UtcNow);
        await ledger.EnsureOpenAsync(date, cancellationToken).ConfigureAwait(false);
        var movement = await consumer.ConsumeAsync(order, line, quantity, (ProductionMaterialMovement.Issue, date, lotId), cancellationToken).ConfigureAwait(false);
        await consumptions.AddAsync(
            new ManufacturingMesConsumption
            {
                PhaseId = phase.Id,
                ProductionOrderLineId = line.Id,
                ItemId = item.Id,
                LotId = lotId,
                LotCode = code,
                Quantity = quantity,
                MaterialMovementId = movement.Id,
                OperatorId = phase.OperatorId,
                ConsumedAt = at,
            },
            cancellationToken).ConfigureAwait(false);
        store.Touch(order);
        store.Save(order);
        runner.Save(phase);
        return phase;
    }

    private async Task<ProductionOrderLine> ComponentLineAsync(ManufacturingMesPhase phase, Guid itemId, CancellationToken cancellationToken)
    {
        var operation = await operations.GetByIdAsync(phase.ProductionOrderOperationId, cancellationToken).ConfigureAwait(false) ?? throw ProductionOrderErrors.OperationNotFound();
        var orderId = phase.ProductionOrderId;
        var found = (await lines.ListAsync(l => l.ProductionOrderId == orderId && l.ItemId == itemId, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.Id)
            .ToList();
        return found.Find(l => l.OperationSequence == operation.Sequence) ?? found.FirstOrDefault() ?? throw ShopFloorErrors.NotComponent();
    }

    private async Task<Guid?> LotAsync(ManufacturingItem item, string? code, CancellationToken cancellationToken)
    {
        var stockItem = await issuer.RequireStockItemAsync(item, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(stockItem.TrackingType, StockItem.TrackingLot, StringComparison.Ordinal))
        {
            return code is null ? null : throw ShopFloorErrors.LotNotTracked(item.ItemCode);
        }

        if (code is null)
        {
            throw ShopFloorErrors.LotRequired(item.ItemCode);
        }

        var stockItemId = stockItem.Id;
        var lot = (await lots.ListAsync(l => l.StockItemId == stockItemId, cancellationToken).ConfigureAwait(false))
            .FirstOrDefault(l => string.Equals(l.LotNumber, code, StringComparison.OrdinalIgnoreCase))
            ?? throw ShopFloorErrors.LotUnknown(code, item.ItemCode);
        return lot.IsQuarantined ? throw ShopFloorErrors.LotQuarantined(code) : lot.Id;
    }
}
