// <copyright file="JobOpeningNumbers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Reads a number a client sent as a JSON number or as text.</summary>
public static class JobOpeningNumbers
{
    /// <summary>Reads a number.</summary>
    /// <param name="element">The JSON value.</param>
    /// <returns>The number, or <see langword="null"/> when the value is not numeric.</returns>
    public static decimal? Read(JsonElement element) =>
        element.ValueKind == JsonValueKind.Number ? element.GetDecimal() : ReadText(element);

    private static decimal? ReadText(JsonElement element) =>
        element.ValueKind == JsonValueKind.String && decimal.TryParse(element.GetString(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;
}
