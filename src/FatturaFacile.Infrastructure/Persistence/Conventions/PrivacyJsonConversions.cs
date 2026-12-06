// <copyright file="PrivacyJsonConversions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FatturaFacile.Infrastructure.Persistence.Conventions;

/// <summary>
/// JSON text columns of the privacy compliance records (Laravel "array" casts of the category lists, the legal holds, the
/// erasure summary and the run details), with value comparers so EF Core detects changes.
/// </summary>
public static class PrivacyJsonConversions
{
    /// <summary>
    /// Gets the converter of a string list to a JSON array.
    /// </summary>
    public static ValueConverter<IReadOnlyList<string>, string> StringListConverter { get; } = new(
        value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
        json => ReadList(json));

    /// <summary>
    /// Gets the comparer of string lists (order-sensitive).
    /// </summary>
    public static ValueComparer<IReadOnlyList<string>> StringListComparer { get; } = new(
        (left, right) => left!.SequenceEqual(right!, StringComparer.Ordinal),
        value => value.Aggregate(17, (hash, item) => HashCode.Combine(hash, StringComparer.Ordinal.GetHashCode(item))),
        value => value.ToList());

    /// <summary>
    /// Gets the converter of an optional string list to a JSON array.
    /// </summary>
    public static ValueConverter<IReadOnlyList<string>?, string> OptionalStringListConverter { get; } = new(
        value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
        json => ReadList(json));

    /// <summary>
    /// Gets the comparer of optional string lists (order-sensitive).
    /// </summary>
    public static ValueComparer<IReadOnlyList<string>?> OptionalStringListComparer { get; } = new(
        (left, right) => (left ?? Array.Empty<string>()).SequenceEqual(right ?? Array.Empty<string>(), StringComparer.Ordinal),
        value => (value ?? Array.Empty<string>()).Aggregate(17, (hash, item) => HashCode.Combine(hash, StringComparer.Ordinal.GetHashCode(item))),
        value => value == null ? null : value.ToList());

    /// <summary>
    /// Gets the converter of a free-form JSON value to its text.
    /// </summary>
    public static ValueConverter<JsonElement, string> JsonElementConverter { get; } = new(
        value => value.GetRawText(),
        json => ReadElement(json));

    /// <summary>
    /// Gets the comparer of free-form JSON values, which treats two values as equal when their JSON text is.
    /// </summary>
    public static ValueComparer<JsonElement> JsonElementComparer { get; } = new(
        (left, right) => string.Equals(left.GetRawText(), right.GetRawText(), StringComparison.Ordinal),
        value => StringComparer.Ordinal.GetHashCode(value.GetRawText()),
        value => value.Clone());

    private static List<string> ReadList(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<string>>(json, JsonSerializerOptions.Default) ?? [];

    private static JsonElement ReadElement(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
