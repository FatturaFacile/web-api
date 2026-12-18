// <copyright file="CreateProductionOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProductionMasterData.Boms;
using FatturaFacile.Application.ProductionMasterData.Common;
using FatturaFacile.Application.ProductionMasterData.Routings;
using FatturaFacile.Application.ProductionOrders.Common;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Handles <see cref="CreateProductionOrderCommand"/>.</summary>
/// <param name="orders">The orders.</param>
/// <param name="items">The items.</param>
/// <param name="boms">The boms.</param>
/// <param name="routings">The routings.</param>
/// <param name="exploder">The effective BOM.</param>
/// <param name="catalog">The effective routing.</param>
/// <param name="reader">The reader.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateProductionOrderCommandHandler(
    IRepository<ManufacturingProductionOrder> orders,
    IRepository<ManufacturingItem> items,
    IRepository<BillOfMaterials> boms,
    IRepository<ManufacturingRouting> routings,
    BomExploder exploder,
    RoutingCatalog catalog,
    ProductionOrderReader reader,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateProductionOrderCommand, ProductionOrderDto>
{
    /// <inheritdoc/>
    public Task<ProductionOrderDto> Handle(CreateProductionOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductionOrderDto> HandleCoreAsync(CreateProductionOrderCommand request, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(request.MfgItemId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw MasterDataErrors.ItemNotFound();
        if (string.Equals(item.EffectiveProcurementType, ManufacturingVocabulary.Buy, StringComparison.Ordinal))
        {
            throw ProductionOrderErrors.Purchased(item.ItemCode);
        }

        var start = request.PlannedStartDate.Value!.Value;
        var bom = await BomAsync(item, request.BomId.Value, start, cancellationToken).ConfigureAwait(false);
        var routing = await RoutingAsync(item, request.RoutingId.Value, start, cancellationToken).ConfigureAwait(false);
        var order = new ManufacturingProductionOrder
        {
            OrderNumber = ProductionAmounts.Number("MO", clock.UtcNow),
            ItemId = item.Id,
            BomId = bom.Id,
            RoutingId = routing?.Id,
            ProjectId = request.ProjectId.Value,
            SalesOrderId = request.SalesOrderId.Value,
            WarehouseId = request.WarehouseId.Value ?? item.DefaultWarehouseId,
            ReceiptWarehouseId = request.ReceiptWarehouseId.Value ?? request.WarehouseId.Value ?? item.DefaultWarehouseId,
            TargetQuantity = ProductionAmounts.Quantity(request.TargetQuantity.Value!.Value),
            Uom = item.Uom,
            PlannedStartDate = start,
            PlannedEndDate = request.PlannedEndDate.Value!.Value,
            Notes = request.Notes.Value,
        };
        await orders.AddAsync(order, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.DescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }

    private async Task<BillOfMaterials> BomAsync(ManufacturingItem item, Guid? given, DateOnly date, CancellationToken cancellationToken)
    {
        var bom = given is { } id
            ? await boms.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            : await exploder.FindEffectiveAsync(item.Id, date, cancellationToken).ConfigureAwait(false);
        return bom is not null && bom.ItemId == item.Id && bom.Status is not (ManufacturingVocabulary.Draft or ManufacturingVocabulary.PendingEcoApproval)
            ? bom
            : throw ProductionOrderErrors.NoReleasedBom(item.ItemCode);
    }

    private async Task<ManufacturingRouting?> RoutingAsync(ManufacturingItem item, Guid? given, DateOnly date, CancellationToken cancellationToken)
    {
        if (given is not { } id)
        {
            return await catalog.FindEffectiveAsync(item.Id, date, cancellationToken).ConfigureAwait(false);
        }

        var routing = await routings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return routing is not null && routing.ItemId == item.Id && string.Equals(routing.Status, ManufacturingVocabulary.Active, StringComparison.Ordinal)
            ? routing
            : throw ProductionOrderErrors.RoutingNotActive();
    }
}
