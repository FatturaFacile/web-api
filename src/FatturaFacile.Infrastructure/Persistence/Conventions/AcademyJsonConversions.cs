// <copyright file="AcademyJsonConversions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Conventions;

/// <summary>
/// The JSON columns of the Academy, written with the snake case names of the Laravel schema.
/// </summary>
public static class AcademyJsonConversions
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>
    /// Stores a property as JSON text and compares it by its serialized form.
    /// </summary>
    /// <typeparam name="TValue">The property type.</typeparam>
    /// <param name="property">The property builder.</param>
    /// <returns>The same builder.</returns>
    public static PropertyBuilder<TValue> HasAcademyJsonConversion<TValue>(this PropertyBuilder<TValue> property)
        where TValue : class
    {
        ArgumentNullException.ThrowIfNull(property);
        _ = property.HasConversion(
            value => Serialize(value),
            json => Deserialize<TValue>(json));
        property.Metadata.SetValueComparer(new Microsoft.EntityFrameworkCore.ChangeTracking.ValueComparer<TValue>(
            (left, right) => string.Equals(Serialize(left), Serialize(right), StringComparison.Ordinal),
            value => StringComparer.Ordinal.GetHashCode(Serialize(value)),
            value => Deserialize<TValue>(Serialize(value))));
        return property;
    }

    private static string Serialize<TValue>(TValue value) => JsonSerializer.Serialize(value, Options);

    private static TValue Deserialize<TValue>(string json)
        where TValue : class =>
        JsonSerializer.Deserialize<TValue>(json, Options)
            ?? throw new InvalidOperationException("A JSON column of the Academy holds no value.");
}
