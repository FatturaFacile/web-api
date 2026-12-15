// <copyright file="PickingWaveOrderSelector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Selects the sales orders a wave can take (Laravel "WaveConsolidationService::eligibleOrders"): open orders of the warehouse that pass
/// the filters and are not covered by a pick list, the most urgent first.
/// </summary>
/// <param name="orders">The sales orders.</param>
/// <param name="orderItems">The sales order lines.</param>
/// <param name="pickLists">The pick lists.</param>
/// <param name="carriers">The shipping carriers.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="waves">The picking waves.</param>
/// <param name="waveOrders">The orders of the picking waves.</param>
/// <param name="clock">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One read model per filter of the selection.")]
public sealed partial class PickingWaveOrderSelector(
    IRepository<SalesOrder> orders,
    IRepository<SalesOrderItem> orderItems,
    IRepository<StockPickList> pickLists,
    IRepository<ShippingCarrier> carriers,
    IRepository<StockItem> stockItems,
    IRepository<PickingWave> waves,
    IRepository<PickingWaveOrder> waveOrders,
    IDateTimeProvider clock)
{
    private const int TimeoutMilliseconds = 1000;
    private static readonly string[] ReservableStatuses = [SalesOrderStatus.Confirmed, SalesOrderStatus.Approved, SalesOrderStatus.InProduction, SalesOrderStatus.InFulfillment];
    private static readonly string[] ClosedPickListStatuses = [StockPickList.Cancelled, StockPickList.Shipped];

    [GeneratedRegex(@"express|overnight|next[_ -]?day|priority", RegexOptions.CultureInvariant, TimeoutMilliseconds)]
    private static partial Regex ExpressMethod { get; }

    [GeneratedRegex(@"economy|eco\b|slow", RegexOptions.CultureInvariant, TimeoutMilliseconds)]
    private static partial Regex EconomyMethod { get; }

    /// <summary>Selects the orders.</summary>
    /// <param name="criteria">The criteria.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders that fit, with their open lines, most urgent first.</returns>
    public Task<IReadOnlyList<PickingWaveCandidate>> SelectAsync(PickingWaveCriteria criteria, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(criteria);
        return SelectCoreAsync(criteria, cancellationToken);
    }

    private static DateOnly? DeliveryDate(SalesOrder order) => order.RequestedDeliveryDate ?? order.DueDate;

    private static string Priority(string? shippingMethod)
    {
        var method = (shippingMethod ?? string.Empty).ToLowerInvariant();
        var slower = EconomyMethod.IsMatch(method) ? WmsDeliveryPriorities.Economy : WmsDeliveryPriorities.Standard;
        return ExpressMethod.IsMatch(method) ? WmsDeliveryPriorities.Express : slower;
    }

    private static bool PassesDates(SalesOrder order, PickingWaveCriteria criteria)
    {
        var date = DeliveryDate(order);
        var afterStart = criteria.DeliveryDateFrom is not { } from || (date is { } early && early >= from);
        var beforeEnd = criteria.DeliveryDateTo is not { } to || (date is { } late && late <= to);
        return afterStart && beforeEnd;
    }

    private static bool PassesPriority(SalesOrder order, PickingWaveCriteria criteria) =>
        string.Equals(criteria.DeliveryPriority, WmsDeliveryPriorities.All, StringComparison.Ordinal)
        || string.Equals(Priority(order.ShippingMethod), criteria.DeliveryPriority, StringComparison.Ordinal);

    private static ILookup<Guid, SalesOrderItem> ByOrder(IEnumerable<SalesOrderItem> items) => items.ToLookup(i => i.SalesOrderId);

    private static bool HasCategoryProduct(IEnumerable<SalesOrderItem> lines, HashSet<Guid>? categoryProducts) =>
        categoryProducts is null || lines.Any(i => i.ProductId is { } product && categoryProducts.Contains(product));

    private static bool Fits(SalesOrder order, IReadOnlyList<SalesOrderItem> all, IReadOnlyList<SalesOrderItem> open, PickingWaveCriteria criteria, HashSet<Guid>? categoryProducts)
    {
        var stocked = open.Count > 0 && (!criteria.SingleLineOnly || open.Count == 1);
        var wanted = HasCategoryProduct(all, categoryProducts) && PassesPriority(order, criteria);
        return stocked && wanted && ShippingAddressParser.Matches(order.ShippingAddress, criteria.CountryCodes, criteria.PostalCodePrefixes, criteria.ShippingZone);
    }

    private static bool Wanted(SalesOrder order, PickingWaveCriteria criteria)
    {
        var customerOk = criteria.CustomerId is not { } customer || order.ContactId == customer;
        var selectedOk = criteria.SalesOrderIds.Count == 0 || criteria.SalesOrderIds.Contains(order.Id);
        return customerOk && selectedOk;
    }

    private bool Keeps(SalesOrder order, PickingWaveCriteria criteria, HashSet<Guid> covered) =>
        !covered.Contains(order.Id) && Wanted(order, criteria) && PassesDates(order, criteria) && PassesCutoff(order, criteria);

    private bool PassesCutoff(SalesOrder order, PickingWaveCriteria criteria)
    {
        if (criteria.CutoffTime is not { } cutoff)
        {
            return true;
        }

        var limit = clock.UtcNow.Date + cutoff.ToTimeSpan();
        var placed = order.ConfirmedAt ?? order.CreatedAt;
        return placed is { } moment && moment <= limit;
    }

    private async Task<IReadOnlyList<PickingWaveCandidate>> SelectCoreAsync(PickingWaveCriteria criteria, CancellationToken cancellationToken)
    {
        var rows = await OrdersAsync(criteria, cancellationToken).ConfigureAwait(false);
        var orderIds = rows.Select(o => o.Id).ToArray();
        var lines = orderIds.Length == 0
            ? ByOrder([])
            : ByOrder(await orderItems.ListAsync(i => orderIds.Contains(i.SalesOrderId), cancellationToken).ConfigureAwait(false));
        var categoryProducts = await CategoryProductsAsync(criteria.ProductCategoryId, cancellationToken).ConfigureAwait(false);
        var result = new List<PickingWaveCandidate>();
        foreach (var order in rows.OrderBy(o => DeliveryDate(o) is null ? 1 : 0).ThenBy(DeliveryDate).ThenBy(o => o.Date).ThenBy(o => o.CreatedAt).ThenBy(o => o.Id))
        {
            var all = lines[order.Id].ToList();
            var open = all.Where(i => i.ProductId is not null && PickingWaveStock.OpenQuantity(i) > 0m).ToList();
            if (Fits(order, all, open, criteria, categoryProducts))
            {
                result.Add(new PickingWaveCandidate(order, open));
            }
        }

        return result;
    }

    private async Task<List<SalesOrder>> OrdersAsync(PickingWaveCriteria criteria, CancellationToken cancellationToken)
    {
        var warehouse = criteria.WarehouseId;
        var covered = (await pickLists.ListAsync(p => p.OriginDocumentId != null && !ClosedPickListStatuses.Contains(p.Status), cancellationToken).ConfigureAwait(false))
            .Select(p => p.OriginDocumentId!.Value)
            .ToHashSet();
        var activeStatuses = WmsPickingWaveStatuses.Active.ToList();
        var activeWaves = (await waves.ListAsync(w => activeStatuses.Contains(w.Status), cancellationToken).ConfigureAwait(false)).Select(w => w.Id).ToList();
        if (activeWaves.Count > 0)
        {
            var taken = await waveOrders.ListAsync(o => activeWaves.Contains(o.PickingWaveId), cancellationToken).ConfigureAwait(false);
            covered.UnionWith(taken.Select(o => o.SalesOrderId));
        }

        var open = await orders.ListAsync(o => ReservableStatuses.Contains(o.Status) && (o.WarehouseId == null || o.WarehouseId == warehouse), cancellationToken).ConfigureAwait(false);
        var rows = open.Where(o => Keeps(o, criteria, covered)).ToList();
        if (criteria.CarrierIds.Count == 0)
        {
            return rows;
        }

        var methods = await CarrierMethodsAsync(criteria.CarrierIds, cancellationToken).ConfigureAwait(false);
        return [.. rows.Where(o => o.ShippingMethod is not null && methods.Contains(o.ShippingMethod.ToLowerInvariant()))];
    }

    private async Task<HashSet<string>> CarrierMethodsAsync(IReadOnlyList<Guid> carrierIds, CancellationToken cancellationToken)
    {
        var ids = carrierIds.ToArray();
        var methods = new HashSet<string>(StringComparer.Ordinal);
        foreach (var carrier in await carriers.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false))
        {
            _ = methods.Add(carrier.Code.ToLowerInvariant());
            _ = methods.Add(carrier.Name.ToLowerInvariant());
        }

        return methods;
    }

    private async Task<HashSet<Guid>?> CategoryProductsAsync(Guid? categoryId, CancellationToken cancellationToken)
    {
        if (categoryId is not { } category)
        {
            return null;
        }

        var rows = await stockItems.ListAsync(i => i.CategoryId == category && i.ProductId != null, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(i => i.ProductId!.Value)];
    }
}
