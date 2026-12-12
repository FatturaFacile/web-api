// <copyright file="ApplyInventoryLandedCostCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Handles <see cref="ApplyInventoryLandedCostCommand"/> (the legacy "ApplyLandedCostDocumentAction" and
/// "InventoryRevaluationService::applyLandedCost"): the shares are stored, the layers gain their unit uplift (kept by the stored shares),
/// the weighted average cost of the items gains the part that stays on hand and the entry is booked on the date of the document. A
/// document that is not a draft is a conflict.
/// </summary>
/// <param name="documents">The documents.</param>
/// <param name="links">The receipts of the documents.</param>
/// <param name="allocations">The shares.</param>
/// <param name="revaluations">The revaluations.</param>
/// <param name="items">The stock items.</param>
/// <param name="allocator">The allocation engine.</param>
/// <param name="keeper">The keeper of the cost layers.</param>
/// <param name="booker">The ledger booking.</param>
/// <param name="reader">The DTO builder.</param>
/// <param name="access">The permission gate.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="actor">The current user.</param>
public sealed class ApplyInventoryLandedCostCommandHandler(
    IRepository<InventoryLandedCostDocument> documents,
    IRepository<InventoryLandedCostReceipt> links,
    IRepository<InventoryLandedCostAllocation> allocations,
    IRepository<InventoryRevaluation> revaluations,
    IRepository<StockItem> items,
    InventoryLandedCostAllocator allocator,
    InventoryCostLayerKeeper keeper,
    InventoryLandedCostBooker booker,
    InventoryLandedCostReader reader,
    InventoryLandedCostAccess access,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    InventoryManagerAccess actor)
    : IRequestHandler<ApplyInventoryLandedCostCommand, InventoryLandedCostDocumentDto>
{
    /// <inheritdoc />
    public Task<InventoryLandedCostDocumentDto> Handle(ApplyInventoryLandedCostCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryLandedCostDocumentDto> HandleCoreAsync(ApplyInventoryLandedCostCommand command, CancellationToken cancellationToken)
    {
        var document = await documents.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryLandedCostDocument), command.Id);
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(document.Status, InventoryLandedCostStatuses.Draft, StringComparison.Ordinal))
        {
            throw InventoryLandedCostErrors.DocumentNotDraft(document.Number, document.Status);
        }

        await booker.AssertOpenAsync(document.DocumentDate, "document_date", cancellationToken).ConfigureAwait(false);
        var receiptIds = (await links.ListAsync(l => l.DocumentId == document.Id, cancellationToken).ConfigureAwait(false)).Select(l => l.PurchaseReceiptId).ToList();
        var lines = await allocator.AllocateAsync(document.AllocationKey, InventoryMath.Amount(document.TotalAmount * document.ExchangeRate), receiptIds, cancellationToken).ConfigureAwait(false);

        var itemIds = lines.Select(l => l.ItemId).Distinct().ToArray();
        var stock = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        foreach (var line in lines)
        {
            var item = stock[line.ItemId];
            var layerUplift = line.ToInventory > 0m && line.LayerRemaining > 0m ? InventoryMath.Quantity(line.ToInventory / line.LayerRemaining) : 0m;
            var averageUplift = 0m;
            if (string.Equals(line.Method, ValuationMethods.WeightedAverage, StringComparison.Ordinal) && line.ToInventory > 0m && line.OnHand > 0m)
            {
                var current = InventoryMath.Quantity(item.CurrentMovingAverageCost);
                var average = InventoryMath.Quantity(((line.OnHand * current) + line.ToInventory) / line.OnHand);
                averageUplift = average - current;
                item.SetCostAndSize(item.StandardCost, average, item.WeightKg, item.VolumeM3);
                items.Update(item);
            }

            await keeper.UpliftAsync(line.CostLayerId, layerUplift, cancellationToken).ConfigureAwait(false);
            var share = new InventoryLandedCostAllocation(document.Id, line.ReceiptId, line.ItemId, line.LotId, line.CostLayerId, line.Method);
            share.AssignTenant(tenants.TenantId);
            share.SetAmounts(line.Basis, (line.Allocated, line.ToInventory, line.ToCogs, line.ToVariance), layerUplift, averageUplift);
            await allocations.AddAsync(share, cancellationToken).ConfigureAwait(false);
        }

        var revaluation = new InventoryRevaluation(
            InventoryRevaluation.LandedCostSource,
            document.Id,
            document.DocumentDate,
            lines.Sum(l => l.ToInventory),
            lines.Sum(l => l.ToCogs),
            lines.Sum(l => l.ToVariance));
        revaluation.AssignTenant(tenants.TenantId);
        var journal = await booker.PostAsync(document, [.. lines.Select(l => (l.ItemId, l.ToInventory, l.ToCogs, l.ToVariance))], document.DocumentDate, cancellationToken).ConfigureAwait(false);
        revaluation.LinkJournal(journal);
        await revaluations.AddAsync(revaluation, cancellationToken).ConfigureAwait(false);
        document.MarkApplied(clock.UtcNow, actor.UserId, journal, revaluation.Id);
        documents.Update(document);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([document], preview: null, cancellationToken).ConfigureAwait(false))[0];
    }
}
