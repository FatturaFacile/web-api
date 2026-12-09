// <copyright file="StatementJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.AgentCommissions.Statements;

/// <summary>
/// Reads the numbers of the JSON that the statements store (the FIRR brackets and the fiscal snapshot), which Laravel writes as
/// text or as JSON numbers.
/// </summary>
public static class StatementJson
{
    /// <summary>Reads a number that is stored as text or as a JSON number.</summary>
    /// <param name="element">The value.</param>
    /// <returns>The number, or <see langword="null"/> when the value is not a number.</returns>
    public static decimal? Number(JsonElement element)
    {
        decimal? number = null;
        if (element.ValueKind == JsonValueKind.Number)
        {
            number = element.GetDecimal();
        }
        else if (element.ValueKind == JsonValueKind.String && decimal.TryParse(element.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed))
        {
            number = parsed;
        }

        return number;
    }

    /// <summary>Reads a number property of an object.</summary>
    /// <param name="parent">The object that holds the property.</param>
    /// <param name="name">The name of the property.</param>
    /// <returns>The number, or <see langword="null"/> when the value is not an object, the property is missing or it is not a number.</returns>
    public static decimal? Property(JsonElement parent, string name)
    {
        decimal? number = null;
        if (parent.ValueKind == JsonValueKind.Object && parent.TryGetProperty(name, out var value))
        {
            number = Number(value);
        }

        return number;
    }
}
