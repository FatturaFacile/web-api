// <copyright file="GroupExportNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The names and texts of the exports.</summary>
public static class GroupExportNames
{
    private const string Forbidden = "\\/?*[]:";
    private const string FormulaStarts = "=+-@\t\r";

    /// <summary>The file name of an export.</summary>
    /// <param name="perimeter">The perimeter.</param>
    /// <param name="extension">The extension.</param>
    /// <returns>The name, with only letters, digits, "-" and "_" taken from the code.</returns>
    public static string File(GroupPerimeter perimeter, string extension)
    {
        ArgumentNullException.ThrowIfNull(perimeter);
        var code = new StringBuilder(perimeter.Code.Length);
        foreach (var character in perimeter.Code)
        {
            _ = code.Append(char.IsAsciiLetterOrDigit(character) || character is '_' or '-' ? character : '-');
        }

        return string.Create(CultureInfo.InvariantCulture, $"consolidation-{code}-{perimeter.FiscalYear}.{extension}");
    }

    /// <summary>A sheet name Excel accepts.</summary>
    /// <param name="text">The wanted name.</param>
    /// <returns>At most 31 characters, without the forbidden ones.</returns>
    public static string Sheet(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        var name = new string([.. text.Take(31).Select(c => Forbidden.Contains(c, StringComparison.Ordinal) ? '-' : c)]);
        return string.IsNullOrWhiteSpace(name) ? "Sheet" : name;
    }

    /// <summary>Keeps a text from being read as a formula by a spreadsheet.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The text, preceded by an apostrophe when it starts like a formula.</returns>
    public static string Cell(string? text)
    {
        var value = text ?? string.Empty;
        return value.Length > 0 && FormulaStarts.Contains(value[0], StringComparison.Ordinal) ? "'" + value : value;
    }
}
