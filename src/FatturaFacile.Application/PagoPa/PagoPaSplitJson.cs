// <copyright file="PagoPaSplitJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Reads and writes the split rules and the transfers stored as JSON.</summary>
public static class PagoPaSplitJson
{
    /// <summary>Reads the stored split rules.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The rules; none when nothing is stored.</returns>
    public static IReadOnlyList<PagoPaSplitRule> Rules(string? json) => Read<PagoPaSplitRule>(json);

    /// <summary>Reads stored transfers.</summary>
    /// <param name="json">The stored JSON.</param>
    /// <returns>The transfers; none when nothing is stored.</returns>
    public static IReadOnlyList<Gateways.PagoPaTransferLine> Transfers(string? json) => Read<Gateways.PagoPaTransferLine>(json);

    /// <summary>Writes a list to be stored.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items.</param>
    /// <returns>The JSON, or <see langword="null"/> for an empty list.</returns>
    public static string? Write<T>(IReadOnlyCollection<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        return items.Count == 0 ? null : JsonSerializer.Serialize(items);
    }

    private static List<T> Read<T>(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<T>>(json) ?? [];
}
