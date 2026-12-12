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
/// Handles <see cref="UpdateValuationItemCommand"/> (the legacy "ChangeValuationMethodAction::updateItem"): only an owner or admin of the
/// tenant may change it. When the effective method or, for standard cost, the standard cost changes with stock on hand, the stock is
/// revalued (an inventory revaluation and its ledger entry) unless the request says otherwise.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="access">The manager check.</param>
/// <param name="revaluer">The revaluation of the stock on hand.</param>
public sealed class UpdateValuationItemCommandHandler(IRepository<StockItem> items, IRepository<StockItemCategory> categories, InventoryManagerAccess access, InventoryMethodRevaluer revaluer)
    : IRequestHandler<UpdateValuationItemCommand, ValuationItemDto>
{
    /// <inheritdoc/>
    public Task<ValuationItemDto> Handle(UpdateValuationItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ValuationRevaluationDto? Map(InventoryRevaluation? revaluation) =>
        revaluation is null
            ? null
            : new ValuationRevaluationDto(revaluation.Id, revaluation.SourceType, revaluation.TotalInventoryDelta, revaluation.TotalCogsDelta, revaluation.JournalEntryId, revaluation.PostingDate);

    private async Task<ValuationItemDto> HandleCoreAsync(UpdateValuationItemCommand command, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(StockItem), command.Id);
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var category = await categories.GetByIdAsync(item.CategoryId, cancellationToken).ConfigureAwait(false);
        var (oldMethod, _) = ValuationMethods.Effective(item.ValuationMethod, category?.ValuationMethod);
        var oldStandard = item.StandardCost;
        var (_, oldValue) = await revaluer.ValueOnHandAsync(item, oldMethod, cancellationToken).ConfigureAwait(false);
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

        var (method, source) = ValuationMethods.Effective(item.ValuationMethod, category?.ValuationMethod);
        var changed = !string.Equals(oldMethod, method, StringComparison.Ordinal)
            || (string.Equals(method, ValuationMethods.StandardCost, StringComparison.Ordinal) && oldStandard != item.StandardCost);
        var revaluation = changed && (command.RevalueOnChange.Value ?? true)
            ? await revaluer.RevalueAsync(item, oldMethod, oldValue, method, cancellationToken).ConfigureAwait(false)
            : null;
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
            item.UpdatedAt,
            Map(revaluation));
    }
}
