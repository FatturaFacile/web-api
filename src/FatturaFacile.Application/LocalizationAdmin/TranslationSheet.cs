// <copyright file="TranslationSheet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Export;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The layout of a translation sheet: "key", then one column per locale.</summary>
public static class TranslationSheet
{
    /// <summary>The heading of the first column.</summary>
    public const string KeyColumn = "key";

    /// <summary>Writes a CSV text cell so that a spreadsheet never evaluates it.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The cell.</returns>
    public static string Guard(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return IsFormula(value) ? "'" + value : value;
    }

    /// <summary>Reverses <see cref="Guard"/>.</summary>
    /// <param name="value">The cell.</param>
    /// <returns>The text.</returns>
    public static string Unguard(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length > 1 && value[0] == '\'' && IsFormula(value[1..]) ? value[1..] : value;
    }

    /// <summary>Writes the CSV sheet.</summary>
    /// <param name="header">The header.</param>
    /// <param name="rows">The rows.</param>
    /// <returns>The text.</returns>
    public static string ToCsv(IReadOnlyList<string> header, IEnumerable<IReadOnlyList<string>> rows)
    {
        ArgumentNullException.ThrowIfNull(header);
        ArgumentNullException.ThrowIfNull(rows);
        var csv = new CsvBuilder();
        csv.Row([.. header]);
        foreach (var row in rows)
        {
            csv.Row([.. row.Select(Guard)]);
        }

        return csv.ToString();
    }

    private static bool IsFormula(string value) => value.Length > 0 && value[0] is '=' or '+' or '-' or '@';
}
