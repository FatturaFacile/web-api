// <copyright file="FixedScaleDecimalAttribute.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Responses;

/// <summary>
/// Serializes a decimal property as a string with a fixed number of decimals (Laravel "decimal:N" cast).
/// </summary>
/// <param name="scale">The number of decimals.</param>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class FixedScaleDecimalAttribute(int scale) : JsonConverterAttribute
{
    /// <summary>
    /// Gets the number of decimals.
    /// </summary>
    public int Scale { get; } = scale;

    /// <inheritdoc/>
    public override JsonConverter CreateConverter(Type typeToConvert) => new FixedScaleDecimalJsonConverter(Scale);
}
