// <copyright file="BalanceLinesPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Ledger.Journals;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// Reads the lines of the balance check of a journal (Laravel "JournalEntryController@validateBalance"): the check is lenient, a
/// value that is not a number counts as zero and no validation error is raised.
/// </summary>
public static class BalanceLinesPayload
{
    /// <summary>
    /// Reads the "lines" array.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The lines; none when the field is missing or not an array.</returns>
    public static IReadOnlyList<BalanceLine> Read(JsonElement body)
    {
        var result = new List<BalanceLine>();
        if (body.ValueKind == JsonValueKind.Object && body.TryGetProperty("lines", out var lines) && lines.ValueKind == JsonValueKind.Array)
        {
            for (var index = 0; index < lines.GetArrayLength(); index++)
            {
                result.Add(ToLine(lines[index]));
            }
        }

        return result;
    }

    private static BalanceLine ToLine(JsonElement element)
    {
        var isObject = element.ValueKind == JsonValueKind.Object;
        return new BalanceLine(
            isObject ? Amount(element, "debit_amount") ?? 0m : 0m,
            isObject ? Amount(element, "credit_amount") ?? 0m : 0m,
            isObject ? Amount(element, "exchange_rate") : null,
            isObject && element.TryGetProperty("currency", out var currency) && currency.ValueKind == JsonValueKind.String ? currency.GetString() : null);
    }

    private static decimal? Amount(JsonElement item, string name)
    {
        decimal? result = null;
        if (item.TryGetProperty(name, out var value)
            && value.ValueKind is JsonValueKind.Number or JsonValueKind.String
            && decimal.TryParse(value.ToString(), NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
        {
            result = parsed;
        }

        return result;
    }
}
