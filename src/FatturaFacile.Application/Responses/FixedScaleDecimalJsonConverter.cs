// <copyright file="FixedScaleDecimalJsonConverter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Responses;

/// <summary>
/// Writes a decimal as a JSON string with a fixed number of decimals, like a Laravel "decimal:N" cast ("12.5000"); a
/// JSON number or a numeric string is read back.
/// </summary>
/// <param name="scale">The number of decimals.</param>
public sealed class FixedScaleDecimalJsonConverter(int scale) : JsonConverter<decimal>
{
    private readonly string _format = "F" + scale.ToString(CultureInfo.InvariantCulture);

    /// <inheritdoc/>
    public override decimal Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        reader.TokenType == JsonTokenType.String
            ? decimal.Parse(reader.GetString()!, NumberStyles.Float, CultureInfo.InvariantCulture)
            : reader.GetDecimal();

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, decimal value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteStringValue(value.ToString(_format, CultureInfo.InvariantCulture));
    }
}
