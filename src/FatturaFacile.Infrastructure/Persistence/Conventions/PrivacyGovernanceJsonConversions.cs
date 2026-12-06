// <copyright file="PrivacyGovernanceJsonConversions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Privacy;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FatturaFacile.Infrastructure.Persistence.Conventions;

/// <summary>
/// JSON text columns of the privacy records (Laravel "array" casts of the transfers and of the run details), written with
/// snake case property names, with value comparers so EF Core detects changes.
/// </summary>
public static class PrivacyGovernanceJsonConversions
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>
    /// Gets the converter of the transfers of a processing activity to a JSON array.
    /// </summary>
    public static ValueConverter<List<RopaCrossBorderTransfer>, string> TransfersConverter { get; } = new(
        value => JsonSerializer.Serialize(value, Options),
        json => Read<RopaCrossBorderTransfer>(json));

    /// <summary>
    /// Gets the comparer of the transfers, which treats two lists as equal when their JSON text is.
    /// </summary>
    public static ValueComparer<List<RopaCrossBorderTransfer>> TransfersComparer { get; } = Comparer<RopaCrossBorderTransfer>();

    /// <summary>
    /// Gets the converter of the details of a retention run to a JSON array.
    /// </summary>
    public static ValueConverter<List<RetentionRunDetail>, string> RunDetailsConverter { get; } = new(
        value => JsonSerializer.Serialize(value, Options),
        json => Read<RetentionRunDetail>(json));

    /// <summary>
    /// Gets the comparer of the run details, which treats two lists as equal when their JSON text is.
    /// </summary>
    public static ValueComparer<List<RetentionRunDetail>> RunDetailsComparer { get; } = Comparer<RetentionRunDetail>();

    private static ValueComparer<List<T>> Comparer<T>() => new(
        (left, right) => string.Equals(JsonSerializer.Serialize(left, Options), JsonSerializer.Serialize(right, Options), StringComparison.Ordinal),
        value => StringComparer.Ordinal.GetHashCode(JsonSerializer.Serialize(value, Options)),
        value => Read<T>(JsonSerializer.Serialize(value, Options)));

    private static List<T> Read<T>(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<T>>(json, Options) ?? [];
}
