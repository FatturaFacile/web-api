// <copyright file="PreShipmentReleaseBehavior.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>
/// The release guard of picking: before a completed pick list ships, the pre-shipment inspections of the picked products are opened and
/// the shipment is refused while a mandatory one is not passed or conceded. It runs outside the transaction of the shipment, so the
/// inspections it opens survive the refusal.
/// </summary>
/// <param name="lists">The pick lists.</param>
/// <param name="lines">The pick lines.</param>
/// <param name="items">The stock items.</param>
/// <param name="inspections">The inspections.</param>
/// <param name="automatic">The automatic inspections.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PreShipmentReleaseBehavior(
    IRepository<StockPickList> lists,
    IRepository<StockPickLine> lines,
    IRepository<StockItem> items,
    IRepository<QualityInspection> inspections,
    AutomaticInspections automatic,
    IUnitOfWork unitOfWork) : IPipelineBehavior<ShipPickListCommand, ShipPickListResultDto>
{
    private const string SourceType = "pick_list";

    /// <inheritdoc />
    public Task<ShipPickListResultDto> Handle(ShipPickListCommand request, RequestHandlerDelegate<ShipPickListResultDto> next, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(next);
        return HandleCoreAsync(request, next, cancellationToken);
    }

    private async Task<ShipPickListResultDto> HandleCoreAsync(ShipPickListCommand request, RequestHandlerDelegate<ShipPickListResultDto> next, CancellationToken cancellationToken)
    {
        var list = await lists.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (list is null || list.ShippedAt is not null || !string.Equals(list.Status, StockPickList.Completed, StringComparison.Ordinal))
        {
            return await next(cancellationToken).ConfigureAwait(false);
        }

        await EnsureReleasedAsync(list, cancellationToken).ConfigureAwait(false);
        return await next(cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureReleasedAsync(StockPickList list, CancellationToken cancellationToken)
    {
        var listId = list.Id;
        var picked = await lines.ListAsync(l => l.StockPickListId == listId && l.QuantityPicked > 0m, cancellationToken).ConfigureAwait(false);
        var itemIds = picked.Select(l => l.StockItemId).Distinct().ToList();
        var products = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false))
            .Where(i => i.ProductId is not null)
            .ToDictionary(i => i.Id, i => i.ProductId!.Value);
        var goods = picked.Where(l => products.ContainsKey(l.StockItemId)).Select(l => new InspectedGoods(products[l.StockItemId], l.QuantityPicked));
        _ = await automatic.OpenAsync(QualityInspectionVocabulary.PreShipment, new InspectionSource(SourceType, listId, list.PickListNumber), goods, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var blocking = await inspections.ListAsync(
            i => i.SourceType == SourceType && i.SourceId == listId && i.BlocksRelease && i.Status != QualityInspectionVocabulary.Cancelled,
            cancellationToken).ConfigureAwait(false);
        if (blocking.Count > 0)
        {
            var numbers = string.Join(", ", blocking.Select(i => i.Number).Order(StringComparer.Ordinal));
            throw new ConflictException(
                "quality_shipment_blocked_by_inspection",
                $"The shipment waits for the quality inspections {numbers}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["inspections"] = numbers });
        }
    }
}
