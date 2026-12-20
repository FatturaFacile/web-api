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

    private static IReadOnlyList<string> DeserializeStrings(string json) =>
        JsonSerializer.Deserialize<List<string>>(json, JsonSerializerOptions.Default) ?? [];

    private static IReadOnlyList<Guid> DeserializeGuids(string json) =>
        JsonSerializer.Deserialize<List<Guid>>(json, JsonSerializerOptions.Default) ?? [];

    private static IReadOnlyList<ArubaAsyncError> DeserializeErrors(string json) =>
        JsonSerializer.Deserialize<List<ArubaAsyncError>>(json, JsonSerializerOptions.Default) ?? [];
}
