// <copyright file="FxEntryLines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Common;

/// <summary>Reads and writes the JSON column "lines" of an accounting entry, the shape Laravel stores (snake case keys).</summary>
public static class FxEntryLines
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <summary>Writes the lines of an entry.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The JSON array.</returns>
    public static string Serialize(IReadOnlyList<FxEntryLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return JsonSerializer.Serialize(lines, Options);
    }

    /// <summary>Reads the lines of an entry.</summary>
    /// <param name="json">The JSON array.</param>
    /// <returns>The lines, empty when the column is blank.</returns>
    public static IReadOnlyList<FxEntryLine> Parse(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<FxEntryLine>>(json, Options) ?? [];

    /// <summary>Adds up the debits of the lines, the amount of an entry.</summary>
    /// <param name="lines">The lines.</param>
    /// <returns>The total of the debits, rounded to cents.</returns>
    public static decimal Total(IReadOnlyList<FxEntryLine> lines)
    {
        ArgumentNullException.ThrowIfNull(lines);
        return FxFormat.Money(lines.Sum(l => l.Debit));
    }
}
