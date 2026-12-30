// <copyright file="SpreadsheetImport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using FatturaFacile.Application.Budgeting.Exchange;
using FatturaFacile.Application.Exceptions;

namespace FatturaFacile.Application.DataExport;

/// <summary>Reads CSV (semicolon or comma) and XLSX uploads, the first row holding the headers.</summary>
public static class SpreadsheetImport
{
    /// <summary>The most data rows of one file.</summary>
    public const int MaxRows = 5000;

    /// <summary>The largest file, in bytes.</summary>
    public const int MaxBytes = 10 * 1024 * 1024;

    private static readonly string[] Extensions = [".csv", ".txt", ".xlsx"];

    /// <summary>Gets the datasets that can be imported.</summary>
    public static IReadOnlyList<string> Datasets { get; } = ["contacts"];

    /// <summary>Gets the target fields of a contact.</summary>
    public static IReadOnlyList<string> ContactFields { get; } =
        ["type", "country", "company_name", "first_name", "last_name", "email", "phone", "vat_number", "fiscal_code", "pec", "sdi_code"];

    /// <summary>Whether a file name has a supported extension.</summary>
    /// <param name="fileName">The name.</param>
    /// <returns>True for csv, txt and xlsx.</returns>
    public static bool IsSupported(string? fileName) =>
        Extensions.Contains(Path.GetExtension(fileName ?? string.Empty), StringComparer.OrdinalIgnoreCase);

    /// <summary>Reads a file.</summary>
    /// <param name="fileName">The file name.</param>
    /// <param name="content">The content.</param>
    /// <returns>The sheet.</returns>
    /// <exception cref="RequestValidationException">The file is unreadable, empty or too long.</exception>
    public static SpreadsheetSheet Read(string fileName, ReadOnlyMemory<byte> content)
    {
        ArgumentNullException.ThrowIfNull(fileName);
        IReadOnlyList<BudgetSheetRow> rows;
        try
        {
            if (fileName.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                rows = BudgetXlsxReader.Read(content, MaxRows + 2);
            }
            else
            {
                var text = Encoding.UTF8.GetString(content.Span).TrimStart((char)0xFEFF);
                var end = text.IndexOf('\n', StringComparison.Ordinal);
                var first = end < 0 ? text : text[..end];
                rows = BudgetCsvReader.ReadText(text, first.AsSpan().Count(';') >= first.AsSpan().Count(',') ? ';' : ',', MaxRows + 2);
            }
        }
        catch (InvalidDataException)
        {
            throw RequestValidationException.ForField("file", "The file cannot be read.");
        }

        if (rows.Count == 0 || rows.Count - 1 > MaxRows)
        {
            var reason = rows.Count == 0 ? "The file is empty." : string.Create(CultureInfo.InvariantCulture, $"The file has more than {MaxRows} rows: split it.");
            throw RequestValidationException.ForField("file", reason);
        }

        return new SpreadsheetSheet([.. rows[0].Cells.Select(c => c.Trim())], [.. rows.Skip(1)]);
    }

    /// <summary>A row as header to text.</summary>
    /// <param name="headers">The headers.</param>
    /// <param name="row">The row.</param>
    /// <returns>The values.</returns>
    public static IReadOnlyDictionary<string, string> Values(IReadOnlyList<string> headers, BudgetSheetRow row)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(row);
        var values = new Dictionary<string, string>(StringComparer.Ordinal);
        for (var position = 0; position < headers.Count; position++)
        {
            values[headers[position]] = position < row.Cells.Count ? row.Cells[position].Trim() : string.Empty;
        }

        return values;
    }

    /// <summary>Suggests the header of each field from the names.</summary>
    /// <param name="headers">The headers.</param>
    /// <param name="fields">The fields.</param>
    /// <returns>The field to header suggestions.</returns>
    public static IReadOnlyDictionary<string, string> Suggest(IReadOnlyList<string> headers, IReadOnlyList<string> fields)
    {
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(fields);
        static string Plain(string text) => new([.. text.Where(char.IsAsciiLetterOrDigit).Select(char.ToLowerInvariant)]);
        var suggested = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var field in fields)
        {
            if (headers.FirstOrDefault(h => string.Equals(Plain(h), Plain(field), StringComparison.Ordinal)) is { } header)
            {
                suggested[field] = header;
            }
        }

        return suggested;
    }
}
