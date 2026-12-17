// <copyright file="JsonLines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.ProductionMasterData;

/// <summary>Reads an array of lines of a body.</summary>
public static class JsonLines
{
    /// <summary>Reads each line with the error prefix "name.index.".</summary>
    /// <typeparam name="T">The line type.</typeparam>
    /// <param name="reader">The reader.</param>
    /// <param name="body">The body.</param>
    /// <param name="name">The array field.</param>
    /// <param name="line">Reads one line.</param>
    /// <returns>The lines, when sent.</returns>
    public static Optional<IReadOnlyList<T>?> Read<T>(JsonFieldReader reader, JsonElement body, string name, Func<JsonElement, string, T> line)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var array = reader.ReadArray(body, name);
        if (!array.HasValue)
        {
            return default;
        }

        IReadOnlyList<T>? lines = array.Value is null
            ? null
            : [.. array.Value.Select((item, index) => line(item, string.Create(CultureInfo.InvariantCulture, $"{name}.{index}.")))];
        return new Optional<IReadOnlyList<T>?>(lines);
    }
}
