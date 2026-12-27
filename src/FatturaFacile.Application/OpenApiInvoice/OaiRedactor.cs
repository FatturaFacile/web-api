// <copyright file="OaiRedactor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Removes credentials, personal data and bulky documents from anything that is stored as a call summary.</summary>
public static class OaiRedactor
{
    /// <summary>The replacement of a hidden value.</summary>
    public const string Hidden = "[redacted]";

    private const int MaxString = 400;
    private const int MaxDepth = 8;

#pragma warning disable IDE0028 // The set needs its comparer.
    private static readonly HashSet<string> Sensitive = new(StringComparer.Ordinal)
    {
        // Credentials and signature material.
        "password", "pin", "token", "secret", "authorization", "apitoken", "xsignatureuser", "xsignaturepassword", "xwebhooksecret",
        "proofofauthority", "document", "headers",

        // Personal data.
        "name", "surname", "email", "phone", "taxcode", "fiscalid", "vatid", "streetaddress", "streetnumber", "address",
        "merchantaddress", "registeredaddress", "iban",
    };
#pragma warning restore IDE0028

    /// <summary>Copies a JSON document hiding what must not be kept.</summary>
    /// <param name="node">The document.</param>
    /// <returns>The redacted copy.</returns>
    public static JsonNode? Redact(JsonNode? node) => Redact(node, 0);

    private static JsonNode? Redact(JsonNode? node, int depth)
    {
        return node switch
        {
            null => null,
            _ when depth > MaxDepth => "[truncated]",
            JsonObject source => new JsonObject(source.Select(pair => KeyValuePair.Create(
                pair.Key,
                pair.Value is not null && (IsSensitive(pair.Key) || IsDocumentText(pair.Key, pair.Value)) ? Hidden : Redact(pair.Value, depth + 1)))),
            JsonArray list => new JsonArray([.. list.Select(item => Redact(item, depth + 1))]),
            JsonValue value when value.TryGetValue<string>(out var text) && text.Length > MaxString => text[..MaxString] + "...",
            _ => node.DeepClone(),
        };
    }

    /// <summary>Gets whether a member is the imported or simulated XML, which carries names and fiscal identifiers.</summary>
    /// <param name="key">The member name.</param>
    /// <param name="value">The member value.</param>
    /// <returns>Whether it is the document.</returns>
    private static bool IsDocumentText(string key, JsonNode value) =>
        key.Equals("invoice", StringComparison.OrdinalIgnoreCase) && value.GetValueKind() == System.Text.Json.JsonValueKind.String;

    private static bool IsSensitive(string key)
    {
        var normalized = key.Replace("_", string.Empty, StringComparison.Ordinal).Replace("-", string.Empty, StringComparison.Ordinal).ToLowerInvariant();
        return Sensitive.Contains(normalized)
            || normalized.EndsWith("password", StringComparison.Ordinal)
            || normalized.EndsWith("token", StringComparison.Ordinal)
            || normalized.EndsWith("secret", StringComparison.Ordinal);
    }
}
