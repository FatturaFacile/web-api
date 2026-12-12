// <copyright file="ReverseInventoryLandedCostCommandHandler.cs" company="Fattura Facile">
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
/// Handles <see cref="ReverseInventoryLandedCostCommand"/> (the legacy "ReverseLandedCostDocumentAction" and
/// "InventoryRevaluationService::reverseLandedCost"): a reversal document "-R" with the negated shares is stored (the negated unit uplifts
/// undo the layers), the weighted average cost loses its uplift, the mirror entry is booked today and the original becomes reversed. Only
/// an applied original can be reversed.
/// </summary>
/// <param name="documents">The documents.</param>
/// <param name="links">The receipts of the documents.</param>
/// <param name="allocations">The shares.</param>
/// <param name="revaluations">The revaluations.</param>
/// <param name="items">The stock items.</param>
/// <param name="keeper">The keeper of the cost layers.</param>
/// <param name="booker">The ledger booking.</param>
/// <param name="reader">The DTO builder.</param>
/// <param name="access">The permission gate.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="actor">The current user.</param>
public sealed class ReverseInventoryLandedCostCommandHandler(
    IRepository<InventoryLandedCostDocument> documents,
    IRepository<InventoryLandedCostReceipt> links,
    IRepository<InventoryLandedCostAllocation> allocations,
    IRepository<InventoryRevaluation> revaluations,
    IRepository<StockItem> items,
    InventoryCostLayerKeeper keeper,
    InventoryLandedCostBooker booker,
    InventoryLandedCostReader reader,
    InventoryLandedCostAccess access,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IDateTimeProvider clock,
    InventoryManagerAccess actor)
    : IRequestHandler<ReverseInventoryLandedCostCommand, InventoryLandedCostDocumentDto>
{
    /// <inheritdoc />
    public Task<InventoryLandedCostDocumentDto> Handle(ReverseInventoryLandedCostCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryLandedCostDocumentDto> HandleCoreAsync(ReverseInventoryLandedCostCommand command, CancellationToken cancellationToken)
    {
        var original = await documents.GetByIdAsync(command.Id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryLandedCostDocument), command.Id);
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(original.Status, InventoryLandedCostStatuses.Applied, StringComparison.Ordinal) || original.ReversalOfId is not null)
        {
            throw InventoryLandedCostErrors.DocumentNotReversible(original.Number);
        }

        var now = clock.UtcNow;
        var date = DateOnly.FromDateTime(now);
        await booker.AssertOpenAsync(date, "reason", cancellationToken).ConfigureAwait(false);
        var reason = command.Reason.Value!;

        var reversal = new InventoryLandedCostDocument(original.Number + "-R", original.CostType, original.AllocationKey, original.Currency, original.ExchangeRate, -original.TotalAmount, date);
        reversal.AssignTenant(tenants.TenantId);
        reversal.Describe(original.SupplierInvoiceId, reason);
        reversal.ReverseOf(original.Id, now, actor.UserId);
        await documents.AddAsync(reversal, cancellationToken).ConfigureAwait(false);
        foreach (var link in await links.ListAsync(l => l.DocumentId == original.Id, cancellationToken).ConfigureAwait(false))
        {
            var copy = new InventoryLandedCostReceipt(reversal.Id, link.PurchaseReceiptId);
            copy.AssignTenant(tenants.TenantId);
            await links.AddAsync(copy, cancellationToken).ConfigureAwait(false);
        }

        var shares = (await allocations.ListAsync(a => a.DocumentId == original.Id, cancellationToken).ConfigureAwait(false)).OrderBy(a => a.Id).ToList();
        var itemIds = shares.Select(s => s.StockItemId).Distinct().ToArray();
        var stock = (await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        foreach (var share in shares)
        {
            if (share.AverageCostUplift > 0m && stock.TryGetValue(share.StockItemId, out var item))
            {
                item.SetCostAndSize(item.StandardCost, Math.Max(0m, InventoryMath.Quantity(item.CurrentMovingAverageCost - share.AverageCostUplift)), item.WeightKg, item.VolumeM3);
                items.Update(item);
            }

            await keeper.UpliftAsync(share.CostLayerId, -share.LayerUnitUplift, cancellationToken).ConfigureAwait(false);
            var mirror = new InventoryLandedCostAllocation(reversal.Id, share.PurchaseReceiptId, share.StockItemId, share.LotId, share.CostLayerId, share.ValuationMethod);
            mirror.AssignTenant(tenants.TenantId);
            mirror.SetAmounts(share.BasisValue, (-share.AllocatedAmount, -share.ToInventoryAmount, -share.ToCogsAmount, -share.ToVarianceAmount), -share.LayerUnitUplift, -share.AverageCostUplift);
            await allocations.AddAsync(mirror, cancellationToken).ConfigureAwait(false);
        }

        var mirrored = shares.ConvertAll(s => (s.StockItemId, -s.ToInventoryAmount, -s.ToCogsAmount, -s.ToVarianceAmount));
        var originalRevaluation = original.RevaluationId is { } revaluationId ? await revaluations.GetByIdAsync(revaluationId, cancellationToken).ConfigureAwait(false) : null;
        var revaluation = new InventoryRevaluation(
            InventoryRevaluation.LandedCostSource,
            reversal.Id,
            date,
            mirrored.Sum(m => m.Item2),
            mirrored.Sum(m => m.Item3),
            mirrored.Sum(m => m.Item4));
        revaluation.AssignTenant(tenants.TenantId);
        if (originalRevaluation is not null)
        {
            revaluation.ReverseOf(originalRevaluation.Id);
            originalRevaluation.MarkReversed();
            revaluations.Update(originalRevaluation);
        }

        var journal = await booker.PostAsync(reversal, mirrored, date, cancellationToken).ConfigureAwait(false);
        revaluation.LinkJournal(journal);
        await revaluations.AddAsync(revaluation, cancellationToken).ConfigureAwait(false);
        reversal.Link(journal, revaluation.Id);
        original.MarkReversed(now, actor.UserId, reason);
        documents.Update(original);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([reversal], preview: null, cancellationToken).ConfigureAwait(false))[0];
    }
}
