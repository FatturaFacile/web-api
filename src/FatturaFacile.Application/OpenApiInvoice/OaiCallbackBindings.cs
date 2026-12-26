// <copyright file="OaiCallbackBindings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Builds the callback bindings of a company, all pointing at its webhook and carrying its secret.</summary>
public static class OaiCallbackBindings
{
    /// <summary>The header carrying the secret.</summary>
    public const string SecretHeader = "X-Webhook-Secret";

    /// <summary>The path of the webhooks.</summary>
    public const string WebhookPathPrefix = "/api/v1/webhooks/openapi-invoice/";

    /// <summary>Builds the bindings.</summary>
    /// <param name="country">The country.</param>
    /// <param name="url">The absolute webhook address.</param>
    /// <param name="secret">The secret in clear.</param>
    /// <param name="retry">The retries asked to the service.</param>
    /// <param name="events">The events to bind, every event of the country when <see langword="null"/>.</param>
    /// <returns>The bindings.</returns>
    public static JsonArray Build(string country, string url, string secret, int retry, IReadOnlyList<string>? events = null)
    {
        var allowed = OaiCountries.CallbackEvents(country);
        var selected = events is null ? allowed : [.. allowed.Where(events.Contains)];
#pragma warning disable IDE0028 // JsonArray is not a collection expression target.
        return new JsonArray([.. selected.Select(name => (JsonNode)Binding(country, url, secret, retry, name))]);
#pragma warning restore IDE0028
    }

    /// <summary>Copies the bindings without the values of their headers.</summary>
    /// <param name="bindings">The bindings.</param>
    /// <returns>The copy to store.</returns>
    public static JsonArray Redact(JsonArray bindings)
    {
        ArgumentNullException.ThrowIfNull(bindings);
        var copy = (JsonArray)bindings.DeepClone();
        foreach (var callback in copy.OfType<JsonObject>().Select(b => b["callback"]).OfType<JsonObject>())
        {
            if (callback["headers"] is JsonObject headers)
            {
                foreach (var name in headers.Select(h => h.Key).ToList())
                {
                    headers[name] = OaiRedactor.Hidden;
                }
            }
        }

        return copy;
    }

    private static JsonObject Binding(string country, string url, string secret, int retry, string name)
    {
        var headers = new JsonObject { [SecretHeader] = secret };
        var custom = new JsonObject { ["event"] = name, ["country"] = country };
        var callback = new JsonObject
        {
            ["method"] = "JSON",
            ["url"] = url,
            ["retry"] = retry,
            ["headers"] = headers,
            ["custom"] = custom,
        };
        return new JsonObject { ["event"] = name, ["callback"] = callback };
    }
}
