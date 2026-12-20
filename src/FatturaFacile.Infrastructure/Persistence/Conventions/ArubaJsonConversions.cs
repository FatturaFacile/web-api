// <copyright file="ArubaJsonConversions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.ArubaEInvoicing;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FatturaFacile.Infrastructure.Persistence.Conventions;

/// <summary>JSON text columns of the Aruba module.</summary>
public static class ArubaJsonConversions
{
    /// <summary>Gets the converter of a list of identifiers to a JSON array.</summary>
    public static ValueConverter<IReadOnlyList<Guid>, string> GuidListConverter { get; } = new(
        value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
        json => DeserializeGuids(json));

    /// <summary>Gets the comparer of lists of identifiers (order-sensitive).</summary>
    public static ValueComparer<IReadOnlyList<Guid>> GuidListComparer { get; } = new(
        (left, right) => left!.SequenceEqual(right!),
        value => value.Aggregate(17, (hash, item) => HashCode.Combine(hash, item)),
        value => value.ToList());

    /// <summary>Gets the converter of a list of texts to a JSON array.</summary>
    public static ValueConverter<IReadOnlyList<string>, string> StringListConverter { get; } = new(
        value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
        json => DeserializeStrings(json));

    /// <summary>Gets the comparer of lists of texts (order-sensitive).</summary>
    public static ValueComparer<IReadOnlyList<string>> StringListComparer { get; } = new(
        (left, right) => left!.SequenceEqual(right!),
        value => value.Aggregate(17, (hash, item) => HashCode.Combine(hash, item)),
        value => value.ToList());

    /// <summary>Gets the converter of the asynchronous errors to a JSON array.</summary>
    public static ValueConverter<IReadOnlyList<ArubaAsyncError>, string> AsyncErrorListConverter { get; } = new(
        value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
        json => DeserializeErrors(json));

    /// <summary>Gets the comparer of the asynchronous errors (order-sensitive).</summary>
    public static ValueComparer<IReadOnlyList<ArubaAsyncError>> AsyncErrorListComparer { get; } = new(
        (left, right) => left!.SequenceEqual(right!),
        value => value.Aggregate(17, (hash, item) => HashCode.Combine(hash, item)),
        value => value.ToList());

    /// <summary>Gets the converter of a map of texts to a JSON object.</summary>
    public static ValueConverter<IReadOnlyDictionary<string, string?>, string> StringMapConverter { get; } = new(
        value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
        json => DeserializeMap(json));

    /// <summary>Gets the comparer of maps of texts.</summary>
    public static ValueComparer<IReadOnlyDictionary<string, string?>> StringMapComparer { get; } = new(
        (left, right) => SameMap(left, right),
        value => HashMap(value),
        value => CopyMap(value));

    private static bool SameMap(IReadOnlyDictionary<string, string?>? left, IReadOnlyDictionary<string, string?>? right) =>
        ReferenceEquals(left, right) || (left is not null && right is not null && SameEntries(left, right));

    private static bool SameEntries(IReadOnlyDictionary<string, string?> left, IReadOnlyDictionary<string, string?> right) =>
        left.Count == right.Count && left.All(pair => right.TryGetValue(pair.Key, out var other) && string.Equals(pair.Value, other, StringComparison.Ordinal));

    private static IReadOnlyDictionary<string, string?> EmptyMap() => new Dictionary<string, string?>(StringComparer.Ordinal);

    private static int HashMap(IReadOnlyDictionary<string, string?> value) =>
        value.Aggregate(17, (hash, pair) => HashCode.Combine(hash, pair.Key, pair.Value));

    private static IReadOnlyDictionary<string, string?> CopyMap(IReadOnlyDictionary<string, string?> value) =>
        new Dictionary<string, string?>(value, StringComparer.Ordinal);

    private static IReadOnlyDictionary<string, string?> DeserializeMap(string json)
    {
        var map = JsonSerializer.Deserialize<Dictionary<string, string?>>(json, JsonSerializerOptions.Default);
        return map switch
        {
            null => EmptyMap(),
            _ => map,
        };
    }

    private static IReadOnlyList<string> DeserializeStrings(string json) =>
        JsonSerializer.Deserialize<List<string>>(json, JsonSerializerOptions.Default) ?? [];

    private static IReadOnlyList<Guid> DeserializeGuids(string json) =>
        JsonSerializer.Deserialize<List<Guid>>(json, JsonSerializerOptions.Default) ?? [];

    private static IReadOnlyList<ArubaAsyncError> DeserializeErrors(string json) =>
        JsonSerializer.Deserialize<List<ArubaAsyncError>>(json, JsonSerializerOptions.Default) ?? [];
}
