// <copyright file="ImportLotsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="ImportLotsCommand"/>: one lot for every sale between two companies of the perimeter that is not imported yet.</summary>
/// <param name="transactions">The intragroup sales.</param>
/// <param name="lots">The lots.</param>
/// <param name="nodes">The entities.</param>
/// <param name="views">The perimeters.</param>
/// <param name="lotViews">The lot views.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportLotsCommandHandler(IRepository<IntragroupTransaction> transactions, IRepository<InventoryProfitLot> lots, IRepository<OwnershipNode> nodes, PerimeterViews views, GroupLotViews lotViews, PerimeterAuditor auditor, IUnitOfWork unitOfWork)
    : IRequestHandler<ImportLotsCommand, IReadOnlyList<LotDto>>
{
    private const string Source = "intercompany";

    /// <inheritdoc/>
    public Task<IReadOnlyList<LotDto>> Handle(ImportLotsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static InventoryProfitLot Lot(GroupPerimeter perimeter, IntragroupTransaction sale, OwnershipNode seller, OwnershipNode buyer)
    {
        var price = GroupMath.Round(sale.SalePrice ?? 0m);
        var isFixed = sale.AssetType.Contains("fixed", StringComparison.OrdinalIgnoreCase) || sale.AssetType.Contains("asset", StringComparison.OrdinalIgnoreCase);
        var margin = sale.MarginAmount ?? (sale.SellerCost is { } cost ? price - cost : 0m);
        var days = Math.Max(0, perimeter.PeriodEnd.DayNumber - sale.TransactionDate.DayNumber);
        var lot = new InventoryProfitLot
        {
            PerimeterId = perimeter.Id,
            Source = Source,
            Kind = isFixed ? "fixed_asset" : GroupUnrealizedProfit.Inventory,
            SellerNodeId = seller.Id,
            BuyerNodeId = buyer.Id,
            ItemReference = string.Create(CultureInfo.InvariantCulture, $"{sale.AssetType} {sale.TransactionDate:yyyy-MM-dd}"),
            LotReference = sale.Id.ToString(),
            OriginalQuantity = 1m,
            RemainingQuantity = GroupMath.Round(sale.RemainingPercentage / 100m),
            UnitTransferPrice = price,
            RemainingValue = isFixed ? price : GroupMath.PercentOf(price, sale.RemainingPercentage),
            SellerCarryingValue = isFixed ? sale.SellerCost : null,
            SellerMarginPct = price == 0m ? 0m : GroupLotCalculator.ClampMargin(GroupMath.Round(margin / price * 100m)),
            UsefulLifeYears = sale.UsefulLifeYears,
            YearsElapsed = isFixed ? decimal.Round(days / 365m, 2, MidpointRounding.AwayFromZero) : null,
            BuyerTaxRatePct = buyer.TaxRatePct,
        };
        GroupLotCalculator.Apply(lot);
        return lot;
    }

    private async Task<IReadOnlyList<LotDto>> HandleCoreAsync(ImportLotsCommand request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireOpenAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var members = (await nodes.ListAsync(n => n.PerimeterId == perimeter.Id && n.CompanyTenantId != null, cancellationToken).ConfigureAwait(false))
            .GroupBy(n => n.CompanyTenantId!.Value)
            .ToDictionary(g => g.Key, g => g.First());
        Guid[] companies = [.. members.Keys];
        var periodEnd = perimeter.PeriodEnd;
        var sales = await transactions.ListAsync(t => companies.Contains(t.SellerTenantId) && companies.Contains(t.BuyerTenantId) && t.TransactionDate <= periodEnd, cancellationToken).ConfigureAwait(false);
        var imported = (await lots.ListAsync(l => l.PerimeterId == perimeter.Id && l.LotReference != null, cancellationToken).ConfigureAwait(false))
            .Select(l => l.LotReference!)
            .ToHashSet(StringComparer.Ordinal);

        List<InventoryProfitLot> created =
        [
            .. sales.OrderBy(s => s.TransactionDate)
                .ThenBy(s => s.Id)
                .Where(s => !imported.Contains(s.Id.ToString()))
                .Select(s => Lot(perimeter, s, members[s.SellerTenantId], members[s.BuyerTenantId])),
        ];
        foreach (var lot in created)
        {
            await lots.AddAsync(lot, cancellationToken).ConfigureAwait(false);
        }

        // A run stays valid when there is nothing new.
        if (created.Count > 0)
        {
            PerimeterViews.Invalidate(perimeter);
            await auditor.RecordAsync(perimeter.Id, "lot_saved", new { count = created.Count, source = Source }, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await lotViews.ViewAsync(perimeter.Id, created, cancellationToken).ConfigureAwait(false);
    }
}
