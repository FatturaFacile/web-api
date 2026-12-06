// <copyright file="Tenant.Preferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Domain.Platform;

/// <content>
/// The preferences of the tenant: the "preferences" subtree of the settings, one object per group.
/// </content>
public sealed partial class Tenant
{
    private const string PreferencesKey = "preferences";
    private const string RegimeFiscaleKey = "regime_fiscale";

    /// <summary>
    /// Gets the preferences of every group; a group without stored values is empty.
    /// </summary>
    /// <returns>The preferences by group, in the order of <see cref="TenantPreferenceGroups.All"/>.</returns>
    public IReadOnlyDictionary<string, JsonElement> Preferences()
    {
        var stored = ReadPreferences(ToObject(Settings));
        Dictionary<string, JsonElement> all = [with(StringComparer.Ordinal)];
        foreach (var group in TenantPreferenceGroups.All)
        {
            all[group] = ToElement(stored.TryGetPropertyValue(group, out var node) && node is JsonObject { Count: > 0 } values ? values : new JsonArray());
        }

        return all;
    }

    /// <summary>
    /// Updates one preference group with already validated values. Object options of the nested keys
    /// ("reconciliation", "ledger_defaults", "accounts", "bank_accounts") are merged with the stored ones, a null removes
    /// an option, and the "fiscal" regime is mirrored to "settings.regime_fiscale".
    /// </summary>
    /// <param name="group">One of <see cref="TenantPreferenceGroups.All"/>.</param>
    /// <param name="values">The values to apply, keyed by option.</param>
    /// <returns>The stored values of the group after the update (an empty array when nothing is stored).</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="group"/> is not a preference group.</exception>
    public JsonElement UpdatePreferences(string group, IReadOnlyDictionary<string, JsonElement> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (!TenantPreferenceGroups.IsValid(group))
        {
            throw new ArgumentOutOfRangeException(nameof(group), group, "The preference group does not exist.");
        }

        var settings = ToObject(Settings);
        var preferences = ReadPreferences(settings);
        var current = preferences[group] as JsonObject ?? [];
        var nested = TenantPreferenceGroups.NestedOptions(group);

        foreach (var (key, value) in values)
        {
            if (nested.Contains(key, StringComparer.Ordinal) && value.ValueKind == JsonValueKind.Object)
            {
                MergeNested(current, key, value, normalizeIbanKeys: string.Equals(key, "bank_accounts", StringComparison.Ordinal));
            }
            else if (value.ValueKind == JsonValueKind.Null)
            {
                _ = current.Remove(key);
            }
            else
            {
                current[key] = JsonNode.Parse(value.GetRawText());
            }
        }

        preferences[group] = current;
        settings[PreferencesKey] = preferences;
        MirrorRegime(settings, group, values);
        Settings = ToDictionary(settings);
        return ToElement(current.Count > 0 ? current : new JsonArray());
    }

    private static void MirrorRegime(JsonObject settings, string group, IReadOnlyDictionary<string, JsonElement> values)
    {
        if (!string.Equals(group, TenantPreferenceGroups.Fiscal, StringComparison.Ordinal) || !values.TryGetValue(RegimeFiscaleKey, out var regime))
        {
            return;
        }

        if (regime.ValueKind == JsonValueKind.Null)
        {
            _ = settings.Remove(RegimeFiscaleKey);
        }
        else
        {
            settings[RegimeFiscaleKey] = JsonNode.Parse(regime.GetRawText());
        }
    }

    private static void MergeNested(JsonObject current, string key, JsonElement value, bool normalizeIbanKeys)
    {
        var merged = current[key] as JsonObject ?? [];
        foreach (var (propertyName, propertyValue) in JsonNode.Parse(value.GetRawText())!.AsObject())
        {
            var name = normalizeIbanKeys ? IbanChecks.Normalize(propertyName) : propertyName;
            merged[name] = propertyValue?.DeepClone();
        }

        foreach (var name in merged.Where(pair => pair.Value is null).Select(pair => pair.Key).ToList())
        {
            _ = merged.Remove(name);
        }

        if (merged.Count == 0)
        {
            _ = current.Remove(key);
        }
        else
        {
            current[key] = merged;
        }
    }

    private static JsonObject ReadPreferences(JsonObject settings) =>
        settings[PreferencesKey] is JsonObject stored ? (JsonObject)stored.DeepClone() : [];

    private static JsonObject ToObject(IReadOnlyDictionary<string, JsonElement>? settings)
    {
        var result = new JsonObject();
        if (settings is null)
        {
            return result;
        }

        foreach (var (key, value) in settings)
        {
            result[key] = JsonNode.Parse(value.GetRawText());
        }

        return result;
    }

    private static Dictionary<string, JsonElement> ToDictionary(JsonObject settings) =>
        settings.ToDictionary(pair => pair.Key, pair => ToElement(pair.Value), StringComparer.Ordinal);

    private static JsonElement ToElement(JsonNode? node) => JsonElement.Parse(node?.ToJsonString() ?? "null");
}
