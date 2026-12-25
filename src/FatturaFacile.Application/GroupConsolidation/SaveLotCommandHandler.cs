// <copyright file="SaveLotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="SaveLotCommand"/>.</summary>
/// <param name="lots">The lots.</param>
/// <param name="nodes">The entities.</param>
/// <param name="views">The perimeters.</param>
/// <param name="lotViews">The lot views.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveLotCommandHandler(IRepository<InventoryProfitLot> lots, IRepository<OwnershipNode> nodes, PerimeterViews views, GroupLotViews lotViews, PerimeterAuditor auditor, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveLotCommand, LotDto>
{
    private const string FixedAsset = "fixed_asset";

    /// <inheritdoc/>
    public Task<LotDto> Handle(SaveLotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SaveLotCommand request, InventoryProfitLot lot)
    {
        lot.Kind = request.Kind.Or(lot.Kind)!;
        lot.SellerNodeId = request.SellerNodeId.Or(fallback: null) ?? lot.SellerNodeId;
        lot.BuyerNodeId = request.BuyerNodeId.Or(fallback: null) ?? lot.BuyerNodeId;
        lot.ItemReference = request.ItemReference.Or(lot.ItemReference)!;
        lot.LotReference = request.LotReference.Or(lot.LotReference);
        lot.OriginalQuantity = request.OriginalQuantity.Or(fallback: null) ?? lot.OriginalQuantity;
        lot.RemainingQuantity = request.RemainingQuantity.Or(fallback: null) ?? lot.RemainingQuantity;
        lot.UnitTransferPrice = request.UnitTransferPrice.Or(fallback: null) ?? lot.UnitTransferPrice;
        lot.RemainingValue = request.RemainingValue.Or(fallback: null) ?? lot.RemainingValue;
        lot.SellerCarryingValue = request.SellerCarryingValue.Or(lot.SellerCarryingValue);
        lot.SellerMarginPct = request.SellerMarginPct.Or(fallback: null) ?? lot.SellerMarginPct;
        lot.UsefulLifeYears = request.UsefulLifeYears.Or(lot.UsefulLifeYears);
        lot.YearsElapsed = request.YearsElapsed.Or(lot.YearsElapsed);
        lot.BuyerTaxRatePct = request.BuyerTaxRatePct.Or(fallback: null) ?? lot.BuyerTaxRatePct;
    }

    private static void DeriveValue(SaveLotCommand request, InventoryProfitLot lot, bool creating)
    {
        // The value of a stock follows its quantity and price unless it is stated.
        var changed = creating || request.RemainingQuantity.HasValue || request.UnitTransferPrice.HasValue;
        if (string.Equals(lot.Kind, GroupUnrealizedProfit.Inventory, StringComparison.Ordinal) && request.RemainingValue.Or(fallback: null) is null && changed)
        {
            lot.RemainingValue = GroupMath.Round(lot.RemainingQuantity * lot.UnitTransferPrice);
        }
    }

    private async Task<LotDto> HandleCoreAsync(SaveLotCommand request, CancellationToken cancellationToken)
    {
        var existing = request.LotId is { } id ? await lotViews.RequireAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var perimeter = await views.RequireOpenAsync(existing?.PerimeterId ?? request.PerimeterId!.Value, cancellationToken).ConfigureAwait(false);
        var lot = existing ?? new InventoryProfitLot { PerimeterId = perimeter.Id, Source = "manual" };
        Apply(request, lot);

        var members = await nodes.ListAsync(n => n.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false);
        var buyer = members.FirstOrDefault(n => n.Id == lot.BuyerNodeId);
        if (buyer is null || lot.SellerNodeId == lot.BuyerNodeId || !members.Any(n => n.Id == lot.SellerNodeId))
        {
            throw GroupConsolidationErrors.LotNodesInvalid();
        }

        if (existing is null && request.BuyerTaxRatePct.Or(fallback: null) is null)
        {
            lot.BuyerTaxRatePct = buyer.TaxRatePct;
        }

        DeriveValue(request, lot, creating: existing is null);
        if (existing is null && string.Equals(lot.Kind, FixedAsset, StringComparison.Ordinal) && lot.SellerCarryingValue is null && request.SellerMarginPct.Or(fallback: null) is null)
        {
            throw GroupConsolidationErrors.LotMarginMissing();
        }

        GroupLotCalculator.Apply(lot);
        if (existing is null)
        {
            await lots.AddAsync(lot, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            lots.Update(lot);
        }

        PerimeterViews.Invalidate(perimeter);
        await auditor.RecordAsync(perimeter.Id, "lot_saved", new { lot_id = lot.Id }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await lotViews.ViewAsync(perimeter.Id, [lot], cancellationToken).ConfigureAwait(false))[0];
    }
}
