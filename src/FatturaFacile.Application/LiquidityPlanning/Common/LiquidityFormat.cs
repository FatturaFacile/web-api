// <copyright file="LiquidityFormat.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.LiquidityPlanning.Common;

/// <summary>Writes and reads the values the liquidity planning API keeps as text: two-decimal amounts and the JSON columns.</summary>
public static class LiquidityFormat
{
    /// <summary>Writes an amount with two decimals, like the Laravel "decimal:2" cast.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The text ("1234.50").</returns>
    public static string Money(decimal value) =>
        Math.Round(value, 2, MidpointRounding.AwayFromZero).ToString("F2", CultureInfo.InvariantCulture);

    /// <summary>Writes an optional amount with two decimals.</summary>
    /// <param name="value">The amount, or null.</param>
    /// <returns>The text, or null.</returns>
    public static string? OptionalMoney(decimal? value) => value is { } amount ? Money(amount) : null;

    /// <summary>Rounds an amount to two decimals the way it is stored.</summary>
    /// <param name="value">The amount.</param>
    /// <returns>The rounded amount.</returns>
    public static decimal Round2(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    /// <summary>Rounds an optional amount to two decimals.</summary>
    /// <param name="value">The amount, or null.</param>
    /// <returns>The rounded amount, or null.</returns>
    public static decimal? Round2(decimal? value) => value is { } amount ? Round2(amount) : null;

    /// <summary>Reads the e-mail addresses a settings row stores.</summary>
    /// <param name="json">The stored JSON array.</param>
    /// <returns>The addresses.</returns>
    public static IReadOnlyList<string> Emails(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        using var document = JsonDocument.Parse(json);
        var emails = new List<string>();
        if (document.RootElement.ValueKind == JsonValueKind.Array)
        {
            for (var index = 0; index < document.RootElement.GetArrayLength(); index++)
            {
                var item = document.RootElement[index];
                if (item.ValueKind == JsonValueKind.String)
                {
                    emails.Add(item.GetString()!);
                }
            }
        }

        return emails;
    }

    /// <summary>Writes the e-mail addresses of a settings row: the distinct ones, in the order sent.</summary>
    /// <param name="emails">The addresses.</param>
    /// <returns>The JSON array.</returns>
    public static string EmailsJson(IEnumerable<string> emails)
    {
        ArgumentNullException.ThrowIfNull(emails);
        return JsonSerializer.Serialize(emails.Distinct(StringComparer.Ordinal).ToList());
    }

    /// <summary>Reads the params of an alert.</summary>
    /// <param name="json">The stored JSON object.</param>
    /// <returns>The values by name.</returns>
    public static IReadOnlyDictionary<string, JsonElement> AlertParams(string? json)
    {
        Dictionary<string, JsonElement> values = [with(StringComparer.Ordinal)];
        if (string.IsNullOrWhiteSpace(json))
        {
            return values;
        }

        using var document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind == JsonValueKind.Object)
        {
            foreach (var (name, value) in document.RootElement.Deserialize<Dictionary<string, JsonElement>>()!)
            {
                values[name] = value;
            }
        }

        return values;
    }
}
