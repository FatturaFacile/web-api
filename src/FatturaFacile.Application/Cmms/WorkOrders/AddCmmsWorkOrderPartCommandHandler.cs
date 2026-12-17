// <copyright file="AddCmmsWorkOrderPartCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="AddCmmsWorkOrderPartCommand"/>.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="parts">The planned parts.</param>
/// <param name="products">The catalogue products.</param>
public sealed class AddCmmsWorkOrderPartCommandHandler(CmmsWorkOrderDesk desk, IRepository<CmmsWorkOrderPlannedPart> parts, IRepository<CatalogProduct> products)
    : IRequestHandler<AddCmmsWorkOrderPartCommand, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(AddCmmsWorkOrderPartCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(AddCmmsWorkOrderPartCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var orderId = order.Id;
        var productId = request.ProductId.Value!.Value;
        var warehouseId = request.WarehouseId.Value;
        var quantity = request.Quantity.Value!.Value;
        var rows = await parts.ListAsync(x => x.WorkOrderId == orderId && x.ProductId == productId && x.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false);
        if (rows.Count > 0)
        {
            rows[0].Quantity += quantity;
            parts.Update(rows[0]);
        }
        else
        {
            var product = (await products.GetByIdAsync(productId, cancellationToken).ConfigureAwait(false))!;
            var part = new CmmsWorkOrderPlannedPart
            {
                WorkOrderId = orderId,
                ProductId = productId,
                WarehouseId = warehouseId,
                Quantity = quantity,
                UnitCost = Math.Round(product.CostPrice, 4, MidpointRounding.AwayFromZero),
            };
            await parts.AddAsync(part, cancellationToken).ConfigureAwait(false);
        }

        return await desk.SaveAndDescribeAsync(order, cancellationToken).ConfigureAwait(false);
    }
}
