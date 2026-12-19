// <copyright file="LmLedgerJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Reads and writes the accrual journal stored with a ledger.</summary>
public static class LmLedgerJson
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Reads the journal; an unreadable value is an empty journal.</summary>
    /// <param name="json">The stored JSON object.</param>
    /// <returns>The accruals by month (yyyy-MM).</returns>
    public static IReadOnlyDictionary<string, LmJournalEntryDto> Journal(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return Empty();
        }

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, LmJournalEntryDto>>(json, Options) is { } found
                ? new Dictionary<string, LmJournalEntryDto>(found, StringComparer.Ordinal)
                : Empty();
        }
        catch (JsonException)
        {
            return Empty();
        }
    }

    /// <summary>Writes the journal.</summary>
    /// <param name="journal">The accruals by month.</param>
    /// <returns>The JSON object.</returns>
    public static string Serialize(IReadOnlyDictionary<string, LmJournalEntryDto> journal)
    {
        ArgumentNullException.ThrowIfNull(journal);
        return JsonSerializer.Serialize(journal, Options);
    }

    private static Dictionary<string, LmJournalEntryDto> Empty() => [with(StringComparer.Ordinal)];
}
