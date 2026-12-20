// <copyright file="OcrProviderSettingsStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Reads and writes the JSON column with the settings of the engines.</summary>
public static class OcrProviderSettingsStore
{
    /// <summary>Reads the settings of every engine.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The settings, by engine.</returns>
    public static IReadOnlyDictionary<string, OcrStoredProviderSettings> Read(string? json)
    {
        var result = new Dictionary<string, OcrStoredProviderSettings>(StringComparer.Ordinal);
        if (string.IsNullOrWhiteSpace(json) || JsonNode.Parse(json) is not JsonObject root)
        {
            return result;
        }

        foreach (var (name, node) in root)
        {
            if (node is JsonObject item)
            {
                result[name] = new OcrStoredProviderSettings(Text(item, "endpoint"), Text(item, "model"), Text(item, "api_key"), Text(item, "languages"));
            }
        }

        return result;
    }

    /// <summary>Writes the settings of every engine.</summary>
    /// <param name="settings">The settings, by engine.</param>
    /// <returns>The JSON to store.</returns>
    public static string Write(IReadOnlyDictionary<string, OcrStoredProviderSettings> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        var root = new JsonObject();
        foreach (var (name, item) in settings.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            root[name] = new JsonObject
            {
                ["endpoint"] = item.Endpoint,
                ["model"] = item.Model,
                ["api_key"] = item.ProtectedApiKey,
                ["languages"] = item.Languages,
            };
        }

        return root.ToJsonString();
    }

    private static string? Text(JsonObject item, string name) => item[name]?.GetValue<string>();
}
