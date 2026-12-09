// <copyright file="JsonListConversions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Conventions;

/// <summary>
/// Nullable lists stored as a JSON array in a text column, like the Laravel "array" cast.
/// </summary>
public static class JsonListConversions
{
    /// <summary>
    /// Stores a nullable list as a JSON array and compares it by its items.
    /// </summary>
    /// <typeparam name="TItem">The item type.</typeparam>
    /// <param name="property">The property builder.</param>
    /// <returns>The same builder.</returns>
    public static PropertyBuilder<IReadOnlyList<TItem>?> HasJsonListConversion<TItem>(this PropertyBuilder<IReadOnlyList<TItem>?> property)
    {
        ArgumentNullException.ThrowIfNull(property);
        _ = property.HasConversion(
            value => value == null ? null : JsonSerializer.Serialize(value, (JsonSerializerOptions?)null),
            json => json == null ? null : JsonSerializer.Deserialize<List<TItem>>(json, (JsonSerializerOptions?)null));
        property.Metadata.SetValueComparer(new ValueComparer<IReadOnlyList<TItem>?>(
            (left, right) => left == null ? right == null : right != null && left.SequenceEqual(right),
            value => value == null ? 0 : value.Aggregate(0, (hash, item) => HashCode.Combine(hash, item)),
            value => value == null ? null : value.ToList()));
        return property;
    }
}
