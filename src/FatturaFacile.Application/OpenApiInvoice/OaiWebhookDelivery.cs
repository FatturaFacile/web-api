// <copyright file="OaiWebhookDelivery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>
/// One callback of OpenAPI.com. The event is taken from the body, from the "custom" echo bound at registration, from a
/// header, and as a last resort from the shape of the document.
/// </summary>
public sealed class OaiWebhookDelivery
{
    /// <summary>An invoice.</summary>
    public const string InvoiceResource = "invoice";

    /// <summary>A receipt.</summary>
    public const string ReceiptResource = "receipt";

    /// <summary>A company configuration.</summary>
    public const string ConfigurationResource = "configuration";

    private const string Agreement = "formal_agreement";
    private const int MaxString = 400;
    private const int MaxAddress = 4000;

    private static readonly JsonDocumentOptions Strict = new() { AllowDuplicateProperties = false };

    private static readonly string[] SecretKeys = ["password", "pin", "token", "secret", "authorization", "x-signature-user", "x-signature-password", "api_token", "x-webhook-secret", "proof_of_authority", "document", "headers"];

    private readonly JsonObject _body;

    private OaiWebhookDelivery(JsonObject body, JsonObject data, string name)
    {
        _body = body;
        Data = data;
        Event = name;
    }

    /// <summary>Gets the event name.</summary>
    public string Event { get; }

    /// <summary>Gets the document of the callback.</summary>
    public JsonObject Data { get; }

    /// <summary>Gets the kind of record.</summary>
    public string Resource => Event switch
    {
        "customer-invoice" or "supplier-invoice" => InvoiceResource,
        "receipt" or "receipt-credentials" or "receipt-retry" or "receipt-error" => ReceiptResource,
        "formal-agreement" => ConfigurationResource,
        _ => "other",
    };

    /// <summary>Gets the identifier of the record at the service.</summary>
    public string? RemoteId => OaiText.Cut(NotEmpty(OaiText.Read(Data, "id")) ?? NotEmpty(OaiText.Read(Data, "_id")), 100);

    /// <summary>Gets the country told by the callback or shown by its details, when there is one.</summary>
    public string? Country =>
        NotEmpty(OaiText.Read(Custom(_body["custom"] ?? (_body["callback"] as JsonObject)?["custom"] ?? Data["custom"]), "country"))
        ?? ShownCountry(Data["details"] as JsonObject);

    /// <summary>Reads a callback.</summary>
    /// <param name="body">The body.</param>
    /// <param name="headerEvent">The event named by a header.</param>
    /// <returns>The delivery.</returns>
    public static OaiWebhookDelivery Parse(JsonObject body, string? headerEvent)
    {
        ArgumentNullException.ThrowIfNull(body);
        var data = body["data"] as JsonObject ?? body;
        var custom = Custom(body["custom"] ?? (body["callback"] as JsonObject)?["custom"] ?? data["custom"]);
        var name = NotEmpty(OaiText.Read(body, "event")) ?? NotEmpty(OaiText.Read(custom, "event")) ?? NotEmpty(headerEvent) ?? Infer(data);
        return new OaiWebhookDelivery(body, data, OaiText.Cut(name, 60)!);
    }

    /// <summary>Reads a body as an object. A member repeated at any depth is refused.</summary>
    /// <param name="body">The raw body; empty counts as an empty object.</param>
    /// <returns>The object, or <see langword="null"/> when the body is not a valid JSON object.</returns>
    public static JsonObject? Read(ReadOnlySpan<byte> body)
    {
        if (body.IsEmpty)
        {
            return [];
        }

        try
        {
            return JsonNode.Parse(body, nodeOptions: null, Strict) as JsonObject;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>Gets the stable fingerprint of the delivery: the same body delivered again is the same event.</summary>
    /// <param name="settingId">The connection that received it.</param>
    /// <returns>The hexadecimal SHA-256.</returns>
    public string Fingerprint(Guid settingId)
    {
        var text = settingId.ToString("N") + "|" + Event + "|" + Canonical(_body)!.ToJsonString();
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    }

    /// <summary>Gets the body to keep: without credentials, long texts cut.</summary>
    /// <returns>The JSON.</returns>
    public string StoredPayload() => Scrub(_body, 0)!.ToJsonString();

    /// <summary>Adds the progress of a formal agreement to a stored Annuaire registration.</summary>
    /// <param name="annuaireJson">The stored registration.</param>
    /// <returns>The new registration.</returns>
    public string MergeFormalAgreement(string? annuaireJson)
    {
        var annuaire = (string.IsNullOrWhiteSpace(annuaireJson) ? null : JsonNode.Parse(annuaireJson)) as JsonObject ?? [];
        var merged = annuaire[Agreement] is JsonObject current ? (JsonObject)current.DeepClone() : [];
        var update = Data[Agreement] as JsonObject
            ?? (Data["annuaire"] as JsonObject)?[Agreement] as JsonObject
            ?? new JsonObject(Data.Where(p => !string.Equals(p.Key, "fiscal_id", StringComparison.Ordinal)).Select(p => KeyValuePair.Create(p.Key, p.Value?.DeepClone())));
        foreach (var (key, value) in (JsonObject)Scrub(update, 0)!)
        {
            merged[key] = value?.DeepClone();
        }

        annuaire[Agreement] = merged;
        return annuaire.ToJsonString();
    }

    private static string? NotEmpty(string? value) => string.IsNullOrEmpty(value) ? null : value;

    private static JsonObject? Custom(JsonNode? node)
    {
        if (node is JsonValue value && value.TryGetValue<string>(out var text))
        {
            try
            {
                return JsonNode.Parse(text, nodeOptions: null, Strict) as JsonObject;
            }
            catch (JsonException)
            {
                return null;
            }
        }

        return node as JsonObject;
    }

    private static string Infer(JsonObject data) => data switch
    {
        _ when data["items"] is not null && data["status"] is not null => Is(data, "status", "failed") ? "receipt-error" : "receipt",
        _ when data["state"] is not null => Is(data, "direction", "incoming") ? "supplier-invoice" : "customer-invoice",
        _ => "unknown",
    };

    private static bool Is(JsonObject data, string name, string value) => string.Equals(OaiText.Read(data, name), value, StringComparison.Ordinal);

    private static JsonNode? Canonical(JsonNode? node) => node switch
    {
        JsonObject source => new JsonObject(source.OrderBy(p => p.Key, StringComparer.Ordinal).Select(p => KeyValuePair.Create(p.Key, Canonical(p.Value)))),
        JsonArray list => new JsonArray([.. list.Select(Canonical)]),
        null => null,
        _ => node.DeepClone(),
    };

    private static bool IsSecret(string key) => SecretKeys.Any(s =>
        key.Equals(s, StringComparison.OrdinalIgnoreCase)
        || key.EndsWith("_" + s, StringComparison.OrdinalIgnoreCase)
        || key.EndsWith("-" + s, StringComparison.OrdinalIgnoreCase));

    private static string? ShownCountry(JsonObject? details) => details switch
    {
        null => null,
        _ when details["sdi_status"] is not null || details["sdi_id"] is not null => Domain.OpenApiInvoice.OaiCountries.Italy,
        _ when details["network"] is not null || details["siren"] is not null => Domain.OpenApiInvoice.OaiCountries.France,
        _ => null,
    };

    /// <summary>Scrubs a member; a download address stays whole, since a cut signed address would be useless.</summary>
    /// <param name="key">The member name.</param>
    /// <param name="value">The member value.</param>
    /// <param name="depth">The depth of the member.</param>
    /// <returns>The value to store.</returns>
    private static JsonNode? Kept(string key, JsonNode? value, int depth) =>
        key.Equals("downloadUrl", StringComparison.OrdinalIgnoreCase) && IsAddress(value) ? value!.DeepClone() : Scrub(value, depth);

    private static bool IsAddress(JsonNode? value) =>
        value is JsonValue address && address.TryGetValue<string>(out var text) && text.Length <= MaxAddress;

    private static JsonNode? Scrub(JsonNode? node, int depth) => node switch
    {
        null => null,
        _ when depth > 8 => "[truncated]",
        JsonObject source => new JsonObject(source.Select(p => KeyValuePair.Create(
            p.Key,
            IsSecret(p.Key) && p.Value is not null ? OaiRedactor.Hidden : Kept(p.Key, p.Value, depth + 1)))),
        JsonArray list => new JsonArray([.. list.Select(i => Scrub(i, depth + 1))]),
        JsonValue value when value.TryGetValue<string>(out var text) && text.Length > MaxString => text[..MaxString] + "...",
        _ => node.DeepClone(),
    };
}
