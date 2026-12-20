// <copyright file="ItalianPayrollJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Reads the JSON columns of the Italian payroll.</summary>
public static class ItalianPayrollJson
{
    /// <summary>Reads a JSON value kept in a column.</summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The value, or null when the column is empty or is not JSON.</returns>
    public static JsonElement? Read(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.Clone();
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
