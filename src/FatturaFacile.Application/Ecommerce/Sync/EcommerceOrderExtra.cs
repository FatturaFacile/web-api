// <copyright file="EcommerceOrderExtra.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// Reads and writes the "extra data" of the mapping of an order: the number, the status as the platform names it, the
/// canonical status and the number of lines that matched no product.
/// </summary>
public static class EcommerceOrderExtra
{
    /// <summary>Reads a text of the extra data.</summary>
    /// <param name="mapping">The mapping.</param>
    /// <param name="key">The name of the value.</param>
    /// <returns>The value, or null.</returns>
    public static string? Read(EcommerceMapping mapping, string key)
    {
        ArgumentNullException.ThrowIfNull(mapping);
        return Parse(mapping)?[key] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
    }

    /// <summary>Builds the extra data of an order.</summary>
    /// <param name="previous">The mapping of an order that was imported before, or null.</param>
    /// <param name="remote">The order.</param>
    /// <param name="unresolved">The lines that matched no product (kept from the first import).</param>
    /// <returns>The JSON object.</returns>
    public static string Write(EcommerceMapping? previous, RemoteOrder remote, int unresolved)
    {
        ArgumentNullException.ThrowIfNull(remote);
        var extra = (previous is null ? null : Parse(previous)) ?? [];
        extra["number"] = remote.Number;
        extra["status"] = remote.Status;
        extra["canonical_status"] = remote.CanonicalStatus;
        if (previous is null)
        {
            extra["unresolved_lines"] = unresolved;
        }

        return extra.ToJsonString();
    }

    private static JsonObject? Parse(EcommerceMapping mapping) =>
        mapping.ExtraDataJson is { } json ? JsonNode.Parse(json) as JsonObject : null;
}
