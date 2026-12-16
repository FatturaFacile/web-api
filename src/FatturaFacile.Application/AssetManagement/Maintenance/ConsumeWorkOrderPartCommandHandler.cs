// <copyright file="ConsumeWorkOrderPartCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Handles <see cref="ConsumeWorkOrderPartCommand"/> at the cost price of the product.</summary>
/// <param name="orders">The work orders.</param>
/// <param name="parts">The spare parts.</param>
/// <param name="products">The products.</param>
/// <param name="issuer">The stock issuer.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ConsumeWorkOrderPartCommandHandler(
    IRepository<MaintenanceWorkOrder> orders,
    IRepository<WorkOrderPart> parts,
    IRepository<CatalogProduct> products,
    SparePartStockIssuer issuer,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IRequestHandler<ConsumeWorkOrderPartCommand, WorkOrderPartDto>
{
    /// <inheritdoc/>
    public Task<WorkOrderPartDto> Handle(ConsumeWorkOrderPartCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkOrderPartDto> HandleCoreAsync(ConsumeWorkOrderPartCommand request, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AssetManagementErrors.WorkOrderNotFound();
        if (!MaintenanceStatuses.TakesParts(order.Status))
        {
            throw AssetManagementErrors.WorkOrderRefusesParts(order.WorkOrderNumber, order.Status);
        }

        var product = (await products.GetByIdAsync(request.ProductId.Value!.Value, cancellationToken).ConfigureAwait(false))!;
        var quantity = Math.Round(request.Quantity.Value!.Value, 4, MidpointRounding.AwayFromZero);
        var unitCost = Math.Round(product.CostPrice, 4, MidpointRounding.AwayFromZero);
        var (warehouseId, movementId) = await issuer.IssueAsync(
            product,
            request.WarehouseId.Value,
            quantity,
            unitCost,
            order.Id,
            "Maintenance work order " + order.WorkOrderNumber,
            cancellationToken).ConfigureAwait(false);
        var part = new WorkOrderPart
        {
            WorkOrderId = order.Id,
            ProductId = product.Id,
            WarehouseId = warehouseId,
            Quantity = quantity,
            UnitCost = unitCost,
            TotalCost = AssetFormat.Round2(quantity * unitCost),
            StockMovementId = movementId,
            ConsumedByUserId = currentUser.UserId,
            ConsumedAt = clock.UtcNow,
        };
        await parts.AddAsync(part, cancellationToken).ConfigureAwait(false);
        order.PartsCost = AssetFormat.Round2(order.PartsCost + part.TotalCost);
        orders.Update(order);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<WorkOrderPartDto>(part);
    }
}
