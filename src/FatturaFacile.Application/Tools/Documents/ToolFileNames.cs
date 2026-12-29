// <copyright file="ToolFileNames.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;

namespace FatturaFacile.Application.Tools.Documents;

/// <summary>Builds the names of the printed files.</summary>
public static class ToolFileNames
{
    private const int MaximumLength = 100;

    /// <summary>Joins the parts into a PDF file name of letters, digits, dots, underscores and hyphens.</summary>
    /// <param name="parts">The parts; empty ones are left out.</param>
    /// <returns>The file name.</returns>
    public static string Pdf(params string?[] parts)
    {
        ArgumentNullException.ThrowIfNull(parts);
        var name = new StringBuilder();
        foreach (var character in string.Join('-', parts.Where(part => !string.IsNullOrWhiteSpace(part))))
        {
            if (char.IsLetterOrDigit(character) || character is '.' or '_')
            {
                _ = name.Append(character);
            }
            else if (name.Length > 0 && name[^1] != '-')
            {
                _ = name.Append('-');
            }
        }

        var result = name.ToString().Trim('-', '.');
        result = result.Length > MaximumLength ? result[..MaximumLength].TrimEnd('-', '.') : result;
        return (result.Length == 0 ? "document" : result) + ".pdf";
    }
}
