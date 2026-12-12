// <copyright file="PalletPlanningService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.Pallets;

/// <summary>
/// Gathers the closed parcels of a warehouse and plans them per destination and carrier.
/// </summary>
/// <param name="stations">The packing stations.</param>
/// <param name="sessions">The packing sessions.</param>
/// <param name="parcels">The parcels.</param>
/// <param name="parcelItems">The parcel content.</param>
/// <param name="builds">The pallet builds.</param>
/// <param name="buildParcels">The parcels on pallets.</param>
/// <param name="orders">The sales orders.</param>
/// <param name="items">The stock items.</param>
/// <param name="profiles">The logistics profiles.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The records one plan reads.")]
public sealed partial class PalletPlanningService(
    IRepository<PackingStation> stations,
    IRepository<PackingSession> sessions,
    IRepository<ShipmentParcel> parcels,
    IRepository<ShipmentParcelItem> parcelItems,
    IRepository<PalletBuild> builds,
    IRepository<PalletBuildParcel> buildParcels,
    IRepository<SalesOrder> orders,
    IRepository<StockItem> items,
    IRepository<ItemLogisticsProfile> profiles)
{
    private const decimal DefaultMaxWeightKg = 800m;
    private const decimal DefaultMaxHeightCm = 180m;
    private const decimal LayerFillPercent = 85m;

    [GeneratedRegex(@"\s+", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Blanks { get; }

    /// <summary>Plans the pallets.</summary>
    /// <param name="criteria">The criteria.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    public Task<PalletPlanDto> PlanAsync(PalletCriteria criteria, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        return PlanCoreAsync(criteria, cancellationToken);
    }

    private static PalletSpec Spec(PalletCriteria criteria)
    {
        var type = criteria.ContainerType.Value ?? WmsContainerTypes.EuroPallet;
        var (length, width) = WmsContainerTypes.Footprint(type)!.Value;
        return new PalletSpec(
            type,
            length,
            width,
            WmsContainerTypes.TareKg(type),
            criteria.MaxWeightKg.Value ?? DefaultMaxWeightKg,
            criteria.MaxHeightCm.Value ?? DefaultMaxHeightCm,
            LayerFillPercent);
    }

    private static (string Key, ParsedAddress Address) Destination(string? shippingAddress, bool byAddress)
    {
        var parsed = ShippingAddressParser.Parse(shippingAddress);
        var postal = parsed.PostalCode is null ? null : Blanks.Replace(parsed.PostalCode, string.Empty).ToUpperInvariant();
        var key = (parsed.Country ?? "??") + "-" + (postal ?? "?");
        if (byAddress)
        {
            var normalized = Blanks.Replace((shippingAddress ?? string.Empty).Trim(), " ").ToUpperInvariant();
            key += "-" + Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)))[..10];
        }

        return (key, new ParsedAddress(parsed.Country, postal));
    }

    private async Task<PalletPlanDto> PlanCoreAsync(PalletCriteria criteria, CancellationToken cancellationToken)
    {
        var spec = Spec(criteria);
        var byAddress = string.Equals(criteria.GroupBy.Value, PalletCriteriaRules.GroupByAddress, StringComparison.Ordinal);
        var rows = await EligibleAsync(criteria, cancellationToken).ConfigureAwait(false);
        var orderIds = rows.Select(p => p.SalesOrderId).Distinct().ToList();
        var orderById = (await orders.ListAsync(o => orderIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var blocked = await UnstackableAsync(rows, cancellationToken).ConfigureAwait(false);
        var wantedKeys = criteria.DestinationKeys.Value;
        var carrierFilter = criteria.Carrier.Value;

        var entries = rows
            .Where(p => orderById.ContainsKey(p.SalesOrderId))
            .Select(p =>
            {
                var order = orderById[p.SalesOrderId];
                var (key, address) = Destination(order.ShippingAddress, byAddress);
                return (Parcel: p, Order: order, Key: key, Address: address, Carrier: (order.ShippingMethod ?? string.Empty).Trim());
            })
            .Where(e => (string.IsNullOrEmpty(carrierFilter) || string.Equals(e.Carrier, carrierFilter, StringComparison.OrdinalIgnoreCase))
                && (wantedKeys is not { Count: > 0 } || wantedKeys.Contains(e.Key, StringComparer.Ordinal)))
            .GroupBy(e => e.Key + "#" + e.Carrier.ToUpperInvariant(), StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal);

        var groups = entries.Select(group =>
        {
            var (_, _, key, address, carrier) = group.First();
            var candidates = group.Select(e => new PalletCandidate(
                e.Parcel.Id,
                e.Parcel.SalesOrderId,
                e.Parcel.ActualWeightKg ?? e.Parcel.TheoreticalWeightKg,
                e.Parcel.LengthCm,
                e.Parcel.WidthCm,
                e.Parcel.HeightCm,
                !blocked.Contains(e.Parcel.Id))).ToList();
            var result = PalletPlanner.Plan(candidates, spec);
            return new PalletPlanGroupDto(
                key,
                address.Country,
                address.PostalCode,
                carrier.Length == 0 ? null : carrier,
                group.Select(e => e.Order).DistinctBy(o => o.Id).Select(o => new PalletOrderRefDto(o.Id, o.OrderNumber)).ToList(),
                candidates.Count,
                result.Pallets,
                result.Unplaced);
        }).ToList();

        var summary = new PalletPlanSummaryDto(
            groups.Count,
            groups.Sum(g => g.Pallets.Count),
            groups.Sum(g => g.ParcelsCount),
            groups.SelectMany(g => g.Orders).Select(o => o.Id).Distinct().Count(),
            groups.Sum(g => g.Unplaced.Count));
        return new PalletPlanDto(spec, byAddress ? PalletCriteriaRules.GroupByAddress : "postal_code", groups, summary);
    }

    private async Task<List<ShipmentParcel>> EligibleAsync(PalletCriteria criteria, CancellationToken cancellationToken)
    {
        var warehouseId = criteria.WarehouseId.Value!.Value;
        var stationIds = (await stations.ListAsync(s => s.WarehouseId == warehouseId, cancellationToken).ConfigureAwait(false)).Select(s => s.Id).ToList();
        var sessionIds = (await sessions.ListAsync(s => stationIds.Contains(s.PackingStationId), cancellationToken).ConfigureAwait(false)).Select(s => s.Id).ToList();
        var rows = await parcels.ListAsync(
            p => sessionIds.Contains(p.PackingSessionId) && p.Status == WmsPackingSessionStatuses.Closed && p.DeliveryNoteId != null,
            cancellationToken).ConfigureAwait(false);
        var buildIds = (await builds.ListAsync(b => b.WarehouseId == warehouseId && b.Status == WmsPalletBuildStatuses.Built, cancellationToken).ConfigureAwait(false)).Select(b => b.Id).ToList();
        var taken = (await buildParcels.ListAsync(p => buildIds.Contains(p.PalletBuildId), cancellationToken).ConfigureAwait(false)).Select(p => p.ShipmentParcelId).ToHashSet();
        var wanted = criteria.SalesOrderIds.Value?.Select(Guid.Parse).ToHashSet();
        return
        [
            .. rows
                .Where(p => !taken.Contains(p.Id) && (wanted is not { Count: > 0 } || wanted.Contains(p.SalesOrderId)))
                .OrderBy(p => p.SalesOrderId)
                .ThenBy(p => p.ParcelNumber),
        ];
    }

    private async Task<HashSet<Guid>> UnstackableAsync(List<ShipmentParcel> rows, CancellationToken cancellationToken)
    {
        var parcelIds = rows.ConvertAll(p => p.Id);
        var content = await parcelItems.ListAsync(i => parcelIds.Contains(i.ShipmentParcelId), cancellationToken).ConfigureAwait(false);
        var productIds = content.Select(i => i.ProductId).OfType<Guid>().Distinct().ToList();
        var stock = await items.ListAsync(i => i.ProductId != null && productIds.Contains(i.ProductId.Value), cancellationToken).ConfigureAwait(false);
        var stockIds = stock.Select(i => i.Id).ToList();
        var flat = (await profiles.ListAsync(p => stockIds.Contains(p.StockItemId) && !p.IsStackable, cancellationToken).ConfigureAwait(false)).Select(p => p.StockItemId).ToHashSet();
        var products = stock.Where(i => flat.Contains(i.Id)).Select(i => i.ProductId!.Value).ToHashSet();
        return [.. content.Where(i => i.ProductId is { } product && products.Contains(product)).Select(i => i.ShipmentParcelId)];
    }
}
