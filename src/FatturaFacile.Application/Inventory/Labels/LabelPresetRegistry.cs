// <copyright file="LabelPresetRegistry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Labels;

/// <summary>
/// Resolves label presets: the factory presets first, then the custom presets the current tenant stored in its "labels"
/// preferences ("custom_presets" and "default_preset").
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The tenant provider.</param>
public sealed class LabelPresetRegistry(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    private const string LabelsGroup = "labels";
    private const string CustomPresets = "custom_presets";
    private const string DefaultPreset = "default_preset";

    /// <summary>
    /// Gets the key of the default preset of the tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The key, or <see langword="null"/> when the tenant has no default preset.</returns>
    public async Task<string?> DefaultKeyAsync(CancellationToken cancellationToken)
    {
        var labels = await LabelsAsync(cancellationToken).ConfigureAwait(false);
        return labels is { } group && group.TryGetProperty(DefaultPreset, out var key) && key.ValueKind == JsonValueKind.String
            ? NonEmpty(key.GetString())
            : null;
    }

    /// <summary>
    /// Finds a preset by key: the factory presets win over the tenant presets.
    /// </summary>
    /// <param name="key">The preset key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preset, or <see langword="null"/> when there is none.</returns>
    public async Task<LabelPreset?> FindAsync(string key, CancellationToken cancellationToken)
    {
        var presets = await PresetsAsync(cancellationToken).ConfigureAwait(false);
        return presets.FirstOrDefault(p => string.Equals(p.Key, key, StringComparison.Ordinal));
    }

    /// <summary>
    /// Lists every preset available to the current tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presets: factory presets, then the custom ones.</returns>
    public async Task<IReadOnlyList<LabelPresetDto>> ListAsync(CancellationToken cancellationToken)
    {
        var defaultKey = await DefaultKeyAsync(cancellationToken).ConfigureAwait(false);
        var presets = await PresetsAsync(cancellationToken).ConfigureAwait(false);
        return [.. presets.Select(p => new LabelPresetDto(p.Key, p.Name, p.IsSystem, string.Equals(p.Key, defaultKey, StringComparison.Ordinal), p.Geometry))];
    }

    private static LabelContentOptionsInput? ReadDefaults(JsonElement preset)
    {
        return preset.TryGetProperty("defaults", out var defaults) && defaults.ValueKind == JsonValueKind.Object
            ? new LabelContentOptionsInput(
                Flag(defaults, "show_name"),
                Flag(defaults, "show_sku"),
                Flag(defaults, "show_price"),
                Flag(defaults, "price_includes_tax"),
                Flag(defaults, "show_barcode"),
                Text(defaults, "barcode_type"),
                Number(defaults, "font_size_pt"))
            : null;
    }

    private static string? NonEmpty(string? text) => string.IsNullOrEmpty(text) ? null : text;

    private static string? Text(JsonElement section, string name) =>
        section.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static decimal? Number(JsonElement section, string name) =>
        section.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out var number) ? number : null;

    private static bool? Flag(JsonElement section, string name) =>
        section.TryGetProperty(name, out var value) && value.ValueKind is JsonValueKind.True or JsonValueKind.False ? value.GetBoolean() : null;

    private async Task<IReadOnlyList<LabelPreset>> PresetsAsync(CancellationToken cancellationToken)
    {
        var presets = new List<LabelPreset>(LabelPresetCatalog.SystemPresets);
        var labels = await LabelsAsync(cancellationToken).ConfigureAwait(false);
        if (labels is { } group && group.TryGetProperty(CustomPresets, out var custom) && custom.ValueKind == JsonValueKind.Object)
        {
            using var entries = custom.EnumerateObject();
            foreach (var entry in entries)
            {
                if (entry.Value.ValueKind != JsonValueKind.Object || presets.Exists(p => string.Equals(p.Key, entry.Name, StringComparison.Ordinal)))
                {
                    continue;
                }

                var name = entry.Value.TryGetProperty("name", out var label) && label.ValueKind == JsonValueKind.String ? label.GetString() : null;
                presets.Add(new LabelPreset(entry.Name, name ?? entry.Name, IsSystem: false, LabelSheetConfig.FromJson(entry.Value), ReadDefaults(entry.Value)));
            }
        }

        return presets;
    }

    private async Task<JsonElement?> LabelsAsync(CancellationToken cancellationToken)
    {
        if (tenantProvider.TenantId is not { } id)
        {
            return null;
        }

        var tenant = await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return tenant is not null && tenant.Preferences().TryGetValue(LabelsGroup, out var labels) && labels.ValueKind == JsonValueKind.Object
            ? labels
            : null;
    }
}
