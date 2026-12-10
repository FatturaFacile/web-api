// <copyright file="CarrierCredentialVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Iam.Common;

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// Stores the connection settings of a carrier (login, secret, sender) protected, and reads them back (the legacy
/// "encrypted:array" cast of "ShippingCarrier"). A credential left out or sent empty keeps its stored value when settings are
/// merged.
/// </summary>
/// <param name="protector">The secret protector.</param>
public sealed class CarrierCredentialVault(ISecretProtector protector)
{
    /// <summary>
    /// Converts the credentials of a request to settings.
    /// </summary>
    /// <param name="credentials">The request credentials (a JSON object), or <see langword="null"/>.</param>
    /// <returns>The settings (empty for a null or non-object value).</returns>
    public static JsonObject From(JsonElement? credentials) =>
        credentials is { ValueKind: JsonValueKind.Object } element ? JsonNode.Parse(element.GetRawText()) as JsonObject ?? [] : [];

    /// <summary>
    /// Merges incoming settings into the stored ones: a nested group (the sender) is merged key by key, and a setting that is null or
    /// empty keeps the stored value.
    /// </summary>
    /// <param name="stored">The stored settings.</param>
    /// <param name="incoming">The incoming settings.</param>
    /// <returns>The merged settings.</returns>
    public static JsonObject Merge(JsonObject stored, JsonObject incoming)
    {
        ArgumentNullException.ThrowIfNull(stored);
        ArgumentNullException.ThrowIfNull(incoming);
        var merged = (JsonObject)stored.DeepClone();
        foreach (var (key, value) in incoming)
        {
            if (value is JsonObject group)
            {
                merged[key] = Merge(stored[key] as JsonObject ?? [], group);
            }
            else if (value is not null && !IsEmpty(value))
            {
                merged[key] = value.DeepClone();
            }
        }

        return merged;
    }

    /// <summary>
    /// Lists the keys of the settings that hold a value (not null, an empty text or an empty group).
    /// </summary>
    /// <param name="credentials">The settings.</param>
    /// <returns>The keys, in stored order.</returns>
    public static IReadOnlyList<string> ConfiguredKeys(JsonObject credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return [.. credentials.Where(p => p.Value is not null && !IsEmpty(p.Value)).Select(p => p.Key)];
    }

    /// <summary>
    /// Reads a text setting.
    /// </summary>
    /// <param name="credentials">The settings.</param>
    /// <param name="key">The key.</param>
    /// <returns>The text, or <see langword="null"/> when it is missing or not a text.</returns>
    public static string? Text(JsonObject credentials, string key)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return credentials[key] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
    }

    /// <summary>
    /// Protects settings for storage.
    /// </summary>
    /// <param name="credentials">The settings.</param>
    /// <returns>The protected text.</returns>
    public string Seal(JsonObject credentials)
    {
        ArgumentNullException.ThrowIfNull(credentials);
        return protector.Protect(credentials.ToJsonString());
    }

    /// <summary>
    /// Reads stored settings.
    /// </summary>
    /// <param name="stored">The protected text, if any.</param>
    /// <returns>The settings (empty when none were stored).</returns>
    public JsonObject Open(string? stored) =>
        string.IsNullOrEmpty(stored) ? [] : JsonNode.Parse(protector.Unprotect(stored)) as JsonObject ?? [];

    private static bool IsEmpty(JsonNode node) => node switch
    {
        JsonObject { Count: 0 } => true,
        JsonArray { Count: 0 } => true,
        JsonValue value => value.TryGetValue<string>(out var text) && text.Length == 0,
        _ => false,
    };
}
