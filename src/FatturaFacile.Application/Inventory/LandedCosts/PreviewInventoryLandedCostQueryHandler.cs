// <copyright file="PreviewInventoryLandedCostQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using MediatR;

namespace FatturaFacile.Application.Inventory.LandedCosts;

/// <summary>
/// Handles <see cref="PreviewInventoryLandedCostQuery"/> (the legacy "CreateLandedCostDocumentAction::preview"): nothing is stored.
/// </summary>
/// <param name="allocator">The allocation engine.</param>
public sealed class PreviewInventoryLandedCostQueryHandler(InventoryLandedCostAllocator allocator)
    : IRequestHandler<PreviewInventoryLandedCostQuery, LandedCostPreviewDto>
{
    /// <inheritdoc />
    public Task<LandedCostPreviewDto> Handle(PreviewInventoryLandedCostQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<LandedCostPreviewDto> HandleCoreAsync(PreviewInventoryLandedCostQuery query, CancellationToken cancellationToken)
    {
        var receipts = await allocator.ResolveReceiptsAsync(query.ReceiptIds.Value, query.PurchaseOrderIds.Value, cancellationToken).ConfigureAwait(false);
        var total = InventoryMath.Amount(InventoryMath.Amount(query.TotalAmount.Value!.Value) * (query.ExchangeRate.Value ?? 1m));
        var lines = await allocator.AllocateAsync(query.AllocationKey.Value!, total, receipts, cancellationToken).ConfigureAwait(false);
        var allocated = lines.Sum(l => l.Allocated);
        return new LandedCostPreviewDto([.. lines.Select(l => l.ToDto())], new LandedCostTotalsDto(InventoryMath.Amount(allocated), InventoryMath.Amount(total - allocated)));
    }
}
