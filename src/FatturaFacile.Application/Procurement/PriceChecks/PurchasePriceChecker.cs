// <copyright file="PurchasePriceChecker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.PriceChecks;

/// <summary>
/// Compares invoice lines with the lines of a purchase order and the list prices of their catalogue entries (Laravel
/// "PurchasePriceCheckService"). A line is matched by article code (supplier part number or internal SKU) and then by
/// description; the price is compared against the order first and the list price second.
/// </summary>
/// <param name="orderLines">The purchase order lines.</param>
/// <param name="catalogs">The catalogue entries.</param>
/// <param name="prices">The price lists.</param>
public sealed class PurchasePriceChecker(IRepository<PurchaseOrderLine> orderLines, IRepository<SupplierCatalog> catalogs, IRepository<SupplierPriceList> prices)
{
    private const int PriceScale = 4;

    /// <summary>
    /// Compares the lines with an order.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="lines">The lines to compare.</param>
    /// <param name="tolerancePercent">The tolerance in percent.</param>
    /// <param name="day">The day the list prices must be valid on.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<PriceCheckDto> CheckAsync(PurchaseOrder order, IReadOnlyList<PriceCheckLineInput> lines, decimal tolerancePercent, DateOnly day, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(lines);
        return CheckCoreAsync(order, lines, tolerancePercent, day, cancellationToken);
    }

    private static decimal Truncate(decimal value) => decimal.Truncate(value * 10000m) / 10000m;

    private static string Price(decimal value) => ProcurementDecimal.Text(value, PriceScale);

    private static string Status(decimal invoiced, decimal ordered, decimal? list, decimal percent, decimal tolerance) =>
        (Math.Abs(percent) > tolerance, invoiced > ordered) switch
        {
            (true, true) => PriceCheckStatuses.AboveOrder,
            (true, false) => PriceCheckStatuses.BelowOrder,
            _ => IsAboveList(invoiced, list, tolerance) ? PriceCheckStatuses.AboveList : PriceCheckStatuses.Ok,
        };

    private static bool IsAboveList(decimal invoiced, decimal? list, decimal tolerance) =>
        list is { } listPrice && invoiced > listPrice && Percent(invoiced - listPrice, listPrice) > tolerance;

    private static decimal Percent(decimal part, decimal whole) => whole != 0m ? ProcurementDecimal.Round(part * 100m / whole, PriceScale) : 0m;

    private static bool MatchesCode(string code, PurchaseOrderLine line, IReadOnlyDictionary<Guid, SupplierCatalog> entries)
    {
        var entry = line.SupplierCatalogId is { } id && entries.TryGetValue(id, out var found) ? found : null;
        return code.Length > 0 && entry is not null && (IsSame(code, entry.SupplierPartNumber) || IsSame(code, entry.InternalSku));
    }

    private static bool IsSame(string left, string? right) => string.Equals(left, right, StringComparison.Ordinal);

    private static bool MatchesDescription(string description, PurchaseOrderLine line) =>
        description.Length > 0 && string.Equals(line.Description.Trim().ToLowerInvariant(), description, StringComparison.Ordinal);

    private static PurchaseOrderLine? Match(PriceCheckLineInput line, IReadOnlyList<PurchaseOrderLine> rows, IReadOnlyDictionary<Guid, SupplierCatalog> entries)
    {
        var code = line.Code?.Trim() ?? string.Empty;
        var description = line.Description?.Trim().ToLowerInvariant() ?? string.Empty;
        return rows.FirstOrDefault(r => MatchesCode(code, r, entries)) ?? rows.FirstOrDefault(r => MatchesDescription(description, r));
    }

    private async Task<PriceCheckDto> CheckCoreAsync(PurchaseOrder order, IReadOnlyList<PriceCheckLineInput> lines, decimal tolerancePercent, DateOnly day, CancellationToken cancellationToken)
    {
        var orderId = order.Id;
        var rows = (await orderLines.ListAsync(l => l.PurchaseOrderId == orderId, cancellationToken).ConfigureAwait(false)).OrderBy(l => l.LineNumber).ToList();
        var catalogIds = rows.Select(l => l.SupplierCatalogId).OfType<Guid>().Distinct().ToList();
        var entries = catalogIds.Count == 0
            ? []
            : (await catalogs.ListAsync(c => catalogIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var tolerance = ProcurementDecimal.Round(tolerancePercent);
        var results = new List<PriceCheckLineDto>(lines.Count);
        foreach (var line in lines)
        {
            results.Add(await CompareAsync(line, rows, entries, tolerance, day, cancellationToken).ConfigureAwait(false));
        }

        return new PriceCheckDto(order.Id, ProcurementDecimal.Text(tolerance), results.Exists(r => !string.Equals(r.Status, PriceCheckStatuses.Ok, StringComparison.Ordinal)), results);
    }

    private async Task<PriceCheckLineDto> CompareAsync(
        PriceCheckLineInput line,
        IReadOnlyList<PurchaseOrderLine> rows,
        IReadOnlyDictionary<Guid, SupplierCatalog> entries,
        decimal tolerance,
        DateOnly day,
        CancellationToken cancellationToken)
    {
        var invoiced = Truncate(line.UnitPrice ?? 0m);
        var quantity = line.Quantity is { } given ? Price(Truncate(given)) : null;
        var match = Match(line, rows, entries);
        if (match is null)
        {
            return new PriceCheckLineDto(line.Code, line.Description, quantity, Price(invoiced), PurchaseOrderLineId: null, OrderedUnitPrice: null, ListUnitPrice: null, VarianceAmount: null, VariancePercent: null, PriceCheckStatuses.Unmatched);
        }

        var ordered = Truncate(match.UnitPrice);
        var list = await ListPriceAsync(match, line.Quantity ?? match.QuantityOrdered, day, cancellationToken).ConfigureAwait(false);
        var variance = invoiced - ordered;
        var percent = ordered > 0m ? Percent(variance, ordered) : 0m;
        return new PriceCheckLineDto(
            line.Code,
            line.Description,
            quantity,
            Price(invoiced),
            match.Id,
            Price(ordered),
            list is { } listed ? Price(listed) : null,
            Price(variance),
            ProcurementDecimal.Text(percent),
            Status(invoiced, ordered, list, percent, tolerance));
    }

    private async Task<decimal?> ListPriceAsync(PurchaseOrderLine line, decimal quantity, DateOnly day, CancellationToken cancellationToken)
    {
        if (line.SupplierCatalogId is not { } catalogId)
        {
            return null;
        }

        var candidates = await prices.ListAsync(p => p.SupplierCatalogId == catalogId, cancellationToken).ConfigureAwait(false);
        return SupplierPriceResolver.Resolve(candidates, quantity, day) is { } price ? Truncate(price.UnitPrice) : null;
    }
}
