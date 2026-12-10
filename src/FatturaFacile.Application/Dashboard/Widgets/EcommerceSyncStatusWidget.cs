// <copyright file="EcommerceSyncStatusWidget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Dashboard.Widgets;

/// <summary>
/// Per channel: orders imported so far, the outcome of the latest order pull (imported, failed, ...) and the time of
/// the last successful synchronisation.
/// </summary>
/// <param name="channels">The channels.</param>
/// <param name="mappings">The mappings of the shops.</param>
public sealed class EcommerceSyncStatusWidget(IRepository<EcommerceChannel> channels, IRepository<EcommerceMapping> mappings) : DashboardWidgetBase
{
    /// <summary>The identifier of the widget.</summary>
    public const string WidgetId = "ecommerce_sync_status";

    /// <inheritdoc/>
    public override string Id => WidgetId;

    /// <inheritdoc/>
    public override string Title => "E-commerce synchronisation";

    /// <inheritdoc/>
    public override string Description => "Imported and failed orders and the last synchronisation of every channel.";

    /// <inheritdoc/>
    public override string Type => "data_table";

    /// <inheritdoc/>
    public override int DefaultWidth => 4;

    /// <inheritdoc/>
    public override int DefaultHeight => 3;

    /// <inheritdoc/>
    public override async Task<object> GetDataAsync(IReadOnlyDictionary<string, JsonElement> settings, CancellationToken cancellationToken)
    {
        var imported = (await mappings.ListAsync(m => m.EntityType == EcommerceEntityTypes.Order, cancellationToken).ConfigureAwait(false))
            .GroupBy(m => m.ChannelId)
            .ToDictionary(g => g.Key, g => g.Count());
        var rows = (await channels.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.Name, StringComparer.Ordinal)
            .Select(c => Row(c, imported.GetValueOrDefault(c.Id)))
            .ToList();
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["channels"] = rows,
            ["total_orders_imported"] = rows.Sum(r => (int)r["orders_imported"]!),
            ["total_failed_last_run"] = rows.Sum(r => r["last_run"] is Dictionary<string, object?> run ? (int)run["failed"]! : 0),
        };
    }

    private static Dictionary<string, object?> Row(EcommerceChannel channel, int imported) =>
        new(StringComparer.Ordinal)
        {
            ["id"] = channel.Id,
            ["name"] = channel.Name,
            ["driver"] = channel.Driver,
            ["is_active"] = channel.IsActive,
            ["last_sync_at"] = channel.LastSyncAt is { } at ? DateTime.SpecifyKind(at, DateTimeKind.Utc).ToString("yyyy-MM-dd'T'HH:mm:ss'Z'", CultureInfo.InvariantCulture) : null,
            ["orders_imported"] = imported,
            ["last_run"] = LastRun(channel.LastSyncSummaryJson),
        };

    private static Dictionary<string, object?>? LastRun(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["at"] = root.TryGetProperty("at", out var at) && at.ValueKind == JsonValueKind.String ? at.GetString() : null,
            ["imported"] = Count(root, "imported"),
            ["updated"] = Count(root, "updated"),
            ["duplicates"] = Count(root, "duplicates"),
            ["failed"] = Count(root, "failed"),
        };
    }

    private static int Count(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : 0;
}
