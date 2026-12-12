// <copyright file="UpdateValuationItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Handles <see cref="UpdateValuationItemCommand"/> (the legacy "ChangeValuationMethodAction::updateItem"): only an owner or admin of the tenant
/// may change it. The ledger revaluation of the stock on hand is not ported: the new method only applies to what is valued from now on.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="access">The manager check.</param>
public sealed class UpdateValuationItemCommandHandler(IRepository<StockItem> items, IRepository<StockItemCategory> categories, InventoryManagerAccess access)
    : IRequestHandler<UpdateValuationItemCommand, ValuationItemDto>
{
    /// <inheritdoc/>
    public Task<ValuationItemDto> Handle(UpdateValuationItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ValuationItemDto> HandleCoreAsync(UpdateValuationItemCommand command, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), command.Id);
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        if (command.ValuationMethod.HasValue)
        {
            item.SetValuationMethod(ValuationMethods.Normalize(command.ValuationMethod.Value));
        }

        item.SetCostAndSize(
            command.StandardCost.HasValue ? command.StandardCost.Value ?? item.StandardCost : item.StandardCost,
            item.CurrentMovingAverageCost,
            command.WeightKg.HasValue ? command.WeightKg.Value : item.WeightKg,
            command.VolumeM3.HasValue ? command.VolumeM3.Value : item.VolumeM3);
        items.Update(item);

        var category = await categories.GetByIdAsync(item.CategoryId, cancellationToken).ConfigureAwait(false);
        var (method, source) = ValuationMethods.Effective(item.ValuationMethod, category?.ValuationMethod);
        return new ValuationItemDto(
            item.Id,
            item.Sku,
            item.Name,
            item.CategoryId,
            ValuationMethods.Normalize(item.ValuationMethod),
            ValuationMethods.Normalize(category?.ValuationMethod),
            method,
            source,
            item.StandardCost,
            item.CurrentMovingAverageCost,
            item.WeightKg,
            item.VolumeM3,
            item.UpdatedAt);
    }
}
