// <copyright file="ConsumeCmmsWorkOrderPartCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AssetManagement.Maintenance;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Application.Cmms.Reorders;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.WorkOrders;

/// <summary>Handles <see cref="ConsumeCmmsWorkOrderPartCommand"/>.</summary>
/// <param name="desk">The work order desk.</param>
/// <param name="parts">The planned parts.</param>
/// <param name="products">The catalogue products.</param>
/// <param name="sender">The commands of the asset module.</param>
/// <param name="clock">The clock.</param>
/// <param name="reorders">Checks the stock of the consumed part.</param>
public sealed class ConsumeCmmsWorkOrderPartCommandHandler(CmmsWorkOrderDesk desk, IRepository<CmmsWorkOrderPlannedPart> parts, IRepository<CatalogProduct> products, ISender sender, IDateTimeProvider clock, CmmsReorderDesk reorders)
    : IRequestHandler<ConsumeCmmsWorkOrderPartCommand, CmmsWorkOrderSheetDto>
{
    /// <inheritdoc/>
    public Task<CmmsWorkOrderSheetDto> Handle(ConsumeCmmsWorkOrderPartCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsWorkOrderSheetDto> HandleCoreAsync(ConsumeCmmsWorkOrderPartCommand request, CancellationToken cancellationToken)
    {
        var order = await desk.RequireEditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var orderId = order.Id;
        var partId = request.PartId;
        var rows = await parts.ListAsync(x => x.Id == partId && x.WorkOrderId == orderId, cancellationToken).ConfigureAwait(false);
        var part = rows.Count > 0 ? rows[0] : throw CmmsErrors.WorkOrderPartNotFound();
        var take = request.Quantity.Value ?? Math.Max(0m, part.Quantity - part.QuantityConsumed);
        if (take <= 0m)
        {
            throw CmmsErrors.PartQuantityInvalid();
        }

        var product = (await products.GetByIdAsync(part.ProductId, cancellationToken).ConfigureAwait(false))!;
        var issue = new ConsumeWorkOrderPartCommand
        {
            Id = orderId,
            ProductId = new Optional<Guid?>(part.ProductId),
            WarehouseId = new Optional<Guid?>(part.WarehouseId),
            Quantity = new Optional<decimal?>(take),
        };
        _ = await sender.Send(issue, cancellationToken).ConfigureAwait(false);
        part.QuantityConsumed += take;
        part.Quantity = Math.Max(part.Quantity, part.QuantityConsumed);
        part.UnitCost = Math.Round(product.CostPrice, 4, MidpointRounding.AwayFromZero);
        part.ConsumedAt = clock.UtcNow;
        parts.Update(part);
        await desk.RecalculateAsync(order, cancellationToken).ConfigureAwait(false);
        var sheet = await desk.SaveAndDescribeAsync(order, cancellationToken).ConfigureAwait(false);
        _ = await reorders.EvaluateAsync(part.ProductId, orderId, cancellationToken).ConfigureAwait(false);
        return sheet;
    }
}
