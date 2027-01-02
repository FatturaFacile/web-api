// <copyright file="OptionalStringJsonConverter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Messaging;

/// <summary>
/// Reads an optional string of a request body: a property the client did not send stays absent, while a sent
/// <see langword="null"/> or text becomes a supplied value.
/// </summary>
public sealed class OptionalStringJsonConverter : JsonConverter<Optional<string?>>
{
    /// <inheritdoc/>
    public override bool HandleNull => true;

    /// <inheritdoc/>
    public override Optional<string?> Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options) =>
        new(reader.TokenType == JsonTokenType.Null ? null : reader.GetString());

    /// <inheritdoc/>
    public override void Write(Utf8JsonWriter writer, Optional<string?> value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        writer.WriteStringValue(value.HasValue ? value.Value : null);
    }
}
