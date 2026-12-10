// <copyright file="InventoryBookBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Book;

/// <summary>
/// Builds the inventory book (the legacy "InventoryBookService"): the quantities per item, lot and warehouse at a date, valued with
/// the method of the item category, and reconciled with the ledger balance of the inventory accounts. There are no cost layers yet,
/// so a FIFO or weighted average item is valued at its moving average cost and a standard cost item at its standard cost.
/// </summary>
/// <param name="balances">The stock balances.</param>
/// <param name="locator">The bin locator.</param>
/// <param name="catalog">The master data of the book.</param>
/// <param name="ledger">The general ledger view.</param>
/// <param name="tenants">The active tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class InventoryBookBuilder(
    StockBalanceReader balances,
    BinLocator locator,
    InventoryBookCatalog catalog,
    InventoryBookLedger ledger,
    ITenantProvider tenants,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The valuation method that values an item at its standard cost.
    /// </summary>
    public const string StandardCost = "standard_cost";

    /// <summary>
    /// Builds a book.
    /// </summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="asOf">The valuation date, or <see langword="null"/> for the last day of the fiscal year.</param>
    /// <param name="warehouseId">The warehouse to limit the book to, if any.</param>
    /// <param name="requireClosed">Whether the period of the valuation date must be closed.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The book.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The fiscal year does not exist or the date is outside it.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The period is not closed although it had to be.</exception>
    public async Task<InventoryBookDto> BuildAsync(int year, DateOnly? asOf, Guid? warehouseId, bool requireClosed, CancellationToken cancellationToken)
    {
        var fiscalYear = await ledger.FindYearAsync(year, cancellationToken).ConfigureAwait(false) ?? throw InventoryErrors.YearNotFound(year);
        var date = asOf ?? fiscalYear.EndDate;
        if (date < fiscalYear.StartDate || date > fiscalYear.EndDate)
        {
            throw InventoryErrors.DateOutsideYear(year, fiscalYear.StartDate, fiscalYear.EndDate);
        }

        if (requireClosed && !await ledger.IsClosedAsync(date, cancellationToken).ConfigureAwait(false))
        {
            throw InventoryErrors.NotClosed(date);
        }

        var quantities = await QuantitiesAsync(date, warehouseId, cancellationToken).ConfigureAwait(false);
        var data = await catalog.LoadAsync(
            [.. quantities.Select(q => q.StockItemId).Distinct()],
            [.. quantities.Where(q => q.LotId is not null).Select(q => q.LotId!.Value).Distinct()],
            [.. quantities.Where(q => q.WarehouseId is not null).Select(q => q.WarehouseId!.Value).Distinct()],
            cancellationToken).ConfigureAwait(false);

        var rows = new List<InventoryBookRowDto>();
        var breakdown = new SortedDictionary<string, (int Rows, decimal Quantity, decimal Value)>(StringComparer.Ordinal);
        var totalQuantity = 0m;
        var totalValue = 0m;
        foreach (var entry in quantities.Where(q => data.Items.ContainsKey(q.StockItemId)))
        {
            var item = data.Items[entry.StockItemId];
            var method = data.Methods.GetValueOrDefault(item.CategoryId) ?? StockItemCategory.DefaultValuationMethod;
            var unitCost = InventoryMath.Quantity(string.Equals(method, StandardCost, StringComparison.Ordinal) ? item.StandardCost : item.CurrentMovingAverageCost);
            var quantity = InventoryMath.Quantity(entry.Quantity);
            var value = InventoryMath.ValueOf(quantity, unitCost);
            rows.Add(new InventoryBookRowDto(
                item.Sku,
                item.Name,
                item.Uom,
                entry.WarehouseId,
                entry.WarehouseId is { } warehouse ? data.WarehouseCodes.GetValueOrDefault(warehouse) : null,
                entry.LotId is { } lot ? data.LotNumbers.GetValueOrDefault(lot) : null,
                InventoryBookSerializer.Four(quantity),
                InventoryBookSerializer.Four(unitCost),
                InventoryBookSerializer.Two(value),
                method));
            var (count, methodQuantity, methodValue) = breakdown.GetValueOrDefault(method);
            breakdown[method] = (count + 1, methodQuantity + quantity, methodValue + value);
            totalQuantity += quantity;
            totalValue += value;
        }

        var ordered = rows
            .OrderBy(r => r.Sku, StringComparer.Ordinal)
            .ThenBy(r => r.WarehouseCode ?? string.Empty, StringComparer.Ordinal)
            .ThenBy(r => r.LotNumber ?? string.Empty, StringComparer.Ordinal)
            .ToList();
        var glBalance = InventoryMath.Amount(await ledger.BalanceAsync(date, cancellationToken).ConfigureAwait(false));
        var methodBreakdown = breakdown.ToDictionary(
            b => b.Key,
            b => new InventoryBookMethodDto(b.Value.Rows, InventoryBookSerializer.Four(InventoryMath.Quantity(b.Value.Quantity)), InventoryBookSerializer.Two(InventoryMath.Amount(b.Value.Value))),
            StringComparer.Ordinal);
        return new InventoryBookDto(
            new InventoryBookMetaDto(year, date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), tenants.TenantId, warehouseId, methodBreakdown, clock.UtcNow),
            ordered,
            new InventoryBookTotalsDto(InventoryBookSerializer.Four(InventoryMath.Quantity(totalQuantity)), InventoryBookSerializer.Two(InventoryMath.Amount(totalValue))),
            new InventoryBookReconciliationDto(InventoryBookSerializer.Two(glBalance), InventoryBookSerializer.Two(InventoryMath.Amount(totalValue - glBalance))));
    }

    private async Task<List<BookQuantity>> QuantitiesAsync(DateOnly date, Guid? warehouseId, CancellationToken cancellationToken)
    {
        var asOfEnd = date.ToDateTime(new TimeOnly(23, 59, 59, 999), DateTimeKind.Utc);
        var stock = await balances.ReadAsync(asOfEnd, cancellationToken).ConfigureAwait(false);
        var located = await locator.LocateAsync([.. stock.Select(s => s.BinId).Distinct()], cancellationToken).ConfigureAwait(false);
        return
        [
            .. stock
                .Select(s => new BookQuantity(s.StockItemId, s.LotId, located.TryGetValue(s.BinId, out var place) ? place.WarehouseId : null, s.Quantity))
                .Where(s => warehouseId is null || s.WarehouseId == warehouseId)
                .GroupBy(s => (s.StockItemId, s.WarehouseId, s.LotId))
                .Select(g => new BookQuantity(g.Key.StockItemId, g.Key.LotId, g.Key.WarehouseId, g.Sum(s => s.Quantity)))
                .Where(s => s.Quantity > 0m),
        ];
    }

    private sealed record BookQuantity(Guid StockItemId, Guid? LotId, Guid? WarehouseId, decimal Quantity);
}
