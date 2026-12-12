// <copyright file="GetValuationSummaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// Handles <see cref="GetValuationSummaryQuery"/>: the active items with the value of their stock now.
/// </summary>
/// <param name="reporter">The valuation reporter.</param>
/// <param name="items">The stock items.</param>
/// <param name="categories">The stock item categories.</param>
/// <param name="clock">The clock.</param>
public sealed class GetValuationSummaryQueryHandler(
    StockValuationReporter reporter,
    IRepository<StockItem> items,
    IRepository<StockItemCategory> categories,
    IDateTimeProvider clock)
    : IRequestHandler<GetValuationSummaryQuery, ValuationSummaryDto>
{
    /// <summary>
    /// The method name the summary reports when no method was forced.
    /// </summary>
    public const string EffectiveMethod = "effective";

    /// <inheritdoc/>
    public Task<ValuationSummaryDto> Handle(GetValuationSummaryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ValuationSummaryDto> HandleCoreAsync(GetValuationSummaryQuery query, CancellationToken cancellationToken)
    {
        var requested = query.ValuationMethod.Value;
        var forced = ValuationMethods.Normalize(requested);
        var report = await reporter.ReportAsync(clock.UtcNow, query.WarehouseId.Value, forced, cancellationToken).ConfigureAwait(false);
        var perItem = report.Items.GroupBy(r => r.StockItemId).ToDictionary(g => g.Key, g => g.Sum(r => r.Value));
        var active = (await items.ListAsync(i => i.IsActive, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sku, StringComparer.Ordinal).ToList();
        var categoryIds = active.Select(i => i.CategoryId).Distinct().ToList();
        var methods = (await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.ValuationMethod);

        var rows = active.ConvertAll(
            i => new ValuationSummaryItemDto(
                i.Id,
                i.Sku,
                i.Name,
                forced ?? ValuationMethods.Effective(i.ValuationMethod, methods.GetValueOrDefault(i.CategoryId)).Method,
                InventoryMath.Amount(perItem.GetValueOrDefault(i.Id))));
        return new ValuationSummaryDto(requested ?? EffectiveMethod, query.WarehouseId.Value, InventoryMath.Amount(rows.Sum(r => r.Valuation)), rows.Count, rows);
    }
}
