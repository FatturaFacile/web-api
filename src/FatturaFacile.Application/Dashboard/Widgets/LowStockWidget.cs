// <copyright file="LowStockWidget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// Active, inventory-tracked products and variants whose stock is at or below their minimum stock; products without
/// a minimum are not monitored.
/// </summary>
/// <param name="reader">The reader of the monitored products.</param>
public sealed class LowStockWidget(ILowStockReader reader) : DashboardWidgetBase
{
    /// <summary>The identifier of the widget.</summary>
    public const string WidgetId = "low_stock_alert";

    /// <inheritdoc/>
    public override string Id => WidgetId;

    /// <inheritdoc/>
    public override string Title => "Low stock";

    /// <inheritdoc/>
    public override string Description => "Products and variants at or below their minimum stock.";

    /// <inheritdoc/>
    public override string Type => "data_table";

    /// <inheritdoc/>
    public override int DefaultWidth => 4;

    /// <inheritdoc/>
    public override int DefaultHeight => 3;

    /// <inheritdoc/>
    public override IReadOnlyList<WidgetOption> Options { get; } = [WidgetOption.Number("limit", 1, 50, 10)];

    /// <inheritdoc/>
    public override Task<object> GetDataAsync(IReadOnlyDictionary<string, JsonElement> settings, CancellationToken cancellationToken) =>
        GetCoreAsync((int)Resolve(settings)["limit"], cancellationToken);

    private async Task<object> GetCoreAsync(int limit, CancellationToken cancellationToken)
    {
        var rows = await reader.ListMonitoredAsync(cancellationToken).ConfigureAwait(false);
        var low = rows
            .Where(r => r.Stock <= r.MinStock)
            .OrderBy(r => r.Stock - r.MinStock)
            .ThenBy(r => r.Sku, StringComparer.Ordinal)
            .ToList();
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["count"] = low.Count,
            ["products"] = low.Take(limit).Select(r => new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["id"] = r.Id,
                ["sku"] = r.Sku,
                ["name"] = r.Name,
                ["is_variant"] = r.IsVariant,
                ["parent_id"] = r.ParentId,
                ["stock"] = r.Stock,
                ["min_stock"] = r.MinStock,
            }).ToList(),
        };
    }
}
