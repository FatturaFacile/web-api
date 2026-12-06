// <copyright file="JsonOptionalExtensions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.Operations;

/// <summary>
/// Helpers that turn JSON arrays and query strings into the inputs of <see cref="JsonFieldReader"/>.
/// </summary>
public static class JsonOptionalExtensions
{
    /// <summary>
    /// Maps the elements of an optional JSON array; an absent or null array stays absent or null.
    /// </summary>
    /// <typeparam name="T">The mapped item type.</typeparam>
    /// <param name="source">The optional elements.</param>
    /// <param name="selector">The mapping of an element and its index.</param>
    /// <returns>The optional mapped items.</returns>
    public static Optional<IReadOnlyList<T>?> Select<T>(this Optional<IReadOnlyList<JsonElement>?> source, Func<JsonElement, int, T> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        if (!source.HasValue)
        {
            return default;
        }

        if (source.Value is null)
        {
            return new Optional<IReadOnlyList<T>?>(value: null);
        }

        IReadOnlyList<T> items = [.. source.Value.Select(selector)];
        return new Optional<IReadOnlyList<T>?>(items);
    }

    /// <summary>
    /// Exposes the query string as a JSON object of strings (the last value of a repeated key wins), so that query
    /// parameters are read with the same <see cref="JsonFieldReader"/> rules as a request body.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The JSON object.</returns>
    public static JsonElement ToJsonObject(this IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var values = query.ToDictionary(pair => pair.Key, pair => pair.Value.LastOrDefault(), StringComparer.Ordinal);
        return JsonSerializer.SerializeToElement(values);
    }
}
