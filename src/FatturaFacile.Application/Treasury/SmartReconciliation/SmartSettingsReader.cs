// <copyright file="SmartSettingsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>Reads the reconciliation preferences of the active tenant.</summary>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The active tenant.</param>
public sealed class SmartSettingsReader(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>Reads the settings; missing values keep their default.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    public async Task<SmartSettings> ReadAsync(CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var defaults = new SmartSettings();
        return Group(tenant) is not { } group
            ? defaults
            : new SmartSettings(
                Number(group, "auto_match_tolerance_amount", defaults.Tolerance),
                Number(group, "max_fee_deduction_amount", defaults.MaxFee),
                !group.TryGetProperty("allow_partial_reconciliation", out var partial) || partial.ValueKind != JsonValueKind.False,
                Number(group, "fx_tolerance_percent", defaults.FxTolerancePercent),
                Number(group, "name_similarity", defaults.NameSimilarity),
                (int)Number(group, "min_confidence", defaults.MinConfidence),
                (int)Number(group, "auto_apply_confidence", defaults.AutoApplyConfidence));
    }

    private static JsonElement? Child(JsonElement parent, string name) =>
        parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(name, out var child) ? child : null;

    private static JsonElement? Group(Tenant? tenant)
    {
        var banking = tenant is not null && tenant.Preferences().TryGetValue("banking", out var stored) ? stored : default;
        var group = Child(banking, "reconciliation");
        return group is { ValueKind: JsonValueKind.Object } ? group : null;
    }

    private static decimal Number(JsonElement group, string name, decimal fallback)
    {
        var value = Child(group, name) ?? default;
        var parsed = 0m;
        var ok = (value.ValueKind == JsonValueKind.Number && value.TryGetDecimal(out parsed))
            || (value.ValueKind == JsonValueKind.String && decimal.TryParse(value.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out parsed));
        return ok ? parsed : fallback;
    }
}
