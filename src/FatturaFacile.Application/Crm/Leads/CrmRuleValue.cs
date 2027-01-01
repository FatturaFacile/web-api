// <copyright file="CrmRuleValue.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Application.Crm.Leads;

/// <summary>Compares a value of a lead with the expected value of a scoring rule.</summary>
public static class CrmRuleValue
{
    private static readonly HashSet<string> FreeEmailProviders =
    [
        with(StringComparer.OrdinalIgnoreCase),
        "gmail.com", "yahoo.com", "hotmail.com", "outlook.com", "libero.it", "icloud.com",
    ];

    /// <summary>Tells whether an address belongs to a company.</summary>
    /// <param name="email">The address.</param>
    /// <returns><see langword="true"/> unless missing or of a free provider.</returns>
    public static bool IsBusinessEmail(string? email)
    {
        var address = email ?? string.Empty;
        var at = address.AsSpan().LastIndexOf('@');
        return at >= 0 && at < address.Length - 1 && !FreeEmailProviders.Contains(address[(at + 1)..]);
    }

    /// <summary>Applies a comparison.</summary>
    /// <param name="actual">The value of the lead.</param>
    /// <param name="comparison">The comparison.</param>
    /// <param name="expected">The expected value as JSON.</param>
    /// <returns>Whether it holds.</returns>
    public static bool Matches(string? actual, string? comparison, string? expected)
    {
        var text = actual?.Trim() ?? string.Empty;
        var value = Parse(expected);
        var blank = text.Length == 0;
        if (string.Equals(comparison, "exists", StringComparison.Ordinal))
        {
            var should = value is not { ValueKind: JsonValueKind.False } && !string.Equals(Text(value), "false", StringComparison.OrdinalIgnoreCase);
            return should != blank;
        }

        var target = Text(value);
        return comparison switch
        {
            "filled" => !blank,
            "empty" => blank,
            "equals" => string.Equals(text, target, StringComparison.OrdinalIgnoreCase),
            "not_equals" => !string.Equals(text, target, StringComparison.OrdinalIgnoreCase),
            "business_email" => IsBusinessEmail(text),
            _ when blank => false,
            "eq" => Same(text, target),
            "in" => List(value).Any(item => Same(text, item)),
            "gte" => Number(text) is { } left && Number(target) is { } right && left >= right,
            "lte" => Number(text) is { } left && Number(target) is { } right && left <= right,
            "between" => Between(text, value),
            "contains" => List(value).Any(item => item.Length > 0 && text.Contains(item, StringComparison.OrdinalIgnoreCase)),
            _ => false,
        };
    }

    private static JsonElement? Parse(string? json)
    {
        if (string.IsNullOrEmpty(json))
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
            return JsonSerializer.SerializeToElement(json);
        }
    }

    private static string Text(JsonElement? value) => value switch
    {
        null or { ValueKind: JsonValueKind.Null } => string.Empty,
        { ValueKind: JsonValueKind.String } text => text.GetString()!.Trim(),
        { } other => other.GetRawText(),
    };

    private static IEnumerable<string> List(JsonElement? value) => value switch
    {
        { ValueKind: JsonValueKind.Array } array => Items(array),
        _ => Text(value).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
    };

    private static List<string> Items(JsonElement array)
    {
        var items = new List<string>();
        using var values = array.EnumerateArray();
        foreach (var item in values)
        {
            items.Add(Text(item));
        }

        return items;
    }

    private static decimal? Number(string? text) =>
        decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) ? number : null;

    private static bool Same(string actual, string expected) =>
        Number(actual) is { } left && Number(expected) is { } right ? left == right : string.Equals(actual, expected, StringComparison.OrdinalIgnoreCase);

    private static bool Between(string actual, JsonElement? value)
    {
        if (Number(actual) is not { } number)
        {
            return false;
        }

        decimal? minimum = null;
        decimal? maximum = null;
        if (value is { ValueKind: JsonValueKind.Array } array)
        {
            var items = Items(array).ConvertAll(Number);
            minimum = items.Count > 0 ? items[0] : null;
            maximum = items.Count > 1 ? items[1] : null;
        }
        else if (value is { ValueKind: JsonValueKind.Object } bounds)
        {
            minimum = bounds.TryGetProperty("min", out var low) ? Number(Text(low)) : null;
            maximum = bounds.TryGetProperty("max", out var high) ? Number(Text(high)) : null;
        }

        return (minimum is not null || maximum is not null) && !(number < minimum) && !(number > maximum);
    }
}
