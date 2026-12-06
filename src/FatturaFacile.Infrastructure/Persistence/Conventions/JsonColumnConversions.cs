// <copyright file="JsonColumnConversions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FatturaFacile.Infrastructure.Persistence.Conventions;

/// <summary>
/// Portable JSON text columns for collections (Laravel "array" casts), with value comparers so EF Core detects changes.
/// </summary>
public static class JsonColumnConversions
{
    /// <summary>
    /// Gets the converter of a string list to a JSON array.
    /// </summary>
    public static ValueConverter<List<string>, string> StringListConverter { get; } = new(
        value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
        json => DeserializeList(json));

    /// <summary>
    /// Gets the comparer of string lists (order-sensitive).
    /// </summary>
    public static ValueComparer<List<string>> StringListComparer { get; } = new(
        (left, right) => left!.SequenceEqual(right!, StringComparer.Ordinal),
        value => value.Aggregate(17, (hash, item) => HashCode.Combine(hash, StringComparer.Ordinal.GetHashCode(item))),
        value => value.ToList());

    /// <summary>
    /// Gets the converter of a string dictionary to a JSON object.
    /// </summary>
    public static ValueConverter<Dictionary<string, string>, string> StringDictionaryConverter { get; } = new(
        value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
        json => DeserializeDictionary(json));

    /// <summary>
    /// Gets the comparer of string dictionaries.
    /// </summary>
    public static ValueComparer<Dictionary<string, string>> StringDictionaryComparer { get; } = new(
        (left, right) => left!.Count == right!.Count && left.All(pair => right.ContainsKey(pair.Key) && string.Equals(right[pair.Key], pair.Value, StringComparison.Ordinal)),
        value => value.Aggregate(17, (hash, pair) => HashCode.Combine(hash, StringComparer.OrdinalIgnoreCase.GetHashCode(pair.Key), StringComparer.Ordinal.GetHashCode(pair.Value))),
        value => new Dictionary<string, string>(value, StringComparer.OrdinalIgnoreCase));

    /// <summary>
    /// Gets the converter of a map of free-form JSON values (the tenant settings) to its JSON text.
    /// </summary>
    public static ValueConverter<IReadOnlyDictionary<string, JsonElement>?, string?> JsonMapConverter { get; } = new(
        value => JsonSerializer.Serialize(value, JsonSerializerOptions.Default),
        json => DeserializeJsonMap(json));

    /// <summary>
    /// Gets the comparer of <see cref="JsonMapConverter"/> values, which treats two maps as equal when their JSON text is.
    /// </summary>
    public static ValueComparer<IReadOnlyDictionary<string, JsonElement>?> JsonMapComparer { get; } = new(
        (left, right) => string.Equals(JsonSerializer.Serialize(left, JsonSerializerOptions.Default), JsonSerializer.Serialize(right, JsonSerializerOptions.Default), StringComparison.Ordinal),
        value => StringComparer.Ordinal.GetHashCode(JsonSerializer.Serialize(value, JsonSerializerOptions.Default)),
        value => DeserializeJsonMap(JsonSerializer.Serialize(value, JsonSerializerOptions.Default)));

    private static IReadOnlyDictionary<string, JsonElement> DeserializeJsonMap(string? json)
    {
        var parsed = string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json, JsonSerializerOptions.Default);
        Dictionary<string, JsonElement> empty = [with(StringComparer.Ordinal)];
        return parsed ?? empty;
    }

    /// <summary>
    /// Reads a JSON array of strings; a blank or "null" value is an empty list.
    /// </summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The list.</returns>
    private static List<string> DeserializeList(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<string>>(json, JsonSerializerOptions.Default) ?? [];

    /// <summary>
    /// Reads a JSON object of strings; a blank or "null" value is an empty dictionary.
    /// </summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The dictionary, with case-insensitive keys.</returns>
    private static Dictionary<string, string> DeserializeDictionary(string? json)
    {
        var parsed = string.IsNullOrWhiteSpace(json) ? null : JsonSerializer.Deserialize<Dictionary<string, string>>(json, JsonSerializerOptions.Default);
        return parsed is null ? new(StringComparer.OrdinalIgnoreCase) : new(parsed, StringComparer.OrdinalIgnoreCase);
    }
}
