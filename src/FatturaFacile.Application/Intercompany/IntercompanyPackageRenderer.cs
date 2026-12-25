// <copyright file="IntercompanyPackageRenderer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Intercompany;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Renders a stored package as a JSON, CSV or Excel file.
/// </summary>
public static class IntercompanyPackageRenderer
{
    /// <summary>The CSV format.</summary>
    public const string Csv = "csv";

    /// <summary>The Excel format.</summary>
    public const string Xlsx = "xlsx";

    private const string Json = "json";

    private const string FormulaStarts = "=+-@\t\r";

    private const string XlsxContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    private static readonly System.Buffers.SearchValues<char> Quoted = System.Buffers.SearchValues.Create(";\"\r\n");

    /// <summary>Renders the file.</summary>
    /// <param name="package">The package.</param>
    /// <param name="format">"csv" or "xlsx"; anything else gives JSON.</param>
    /// <returns>The file.</returns>
    public static IntercompanyFileDto Render(IntercompanyConsolidationPackage package, string? format)
    {
        ArgumentNullException.ThrowIfNull(package);
        var name = "consolidated-package-" + package.Standard + "-" + package.Id;
        using var document = JsonDocument.Parse(package.Payload);
        return format switch
        {
            Csv => new IntercompanyFileDto(name + "." + Csv, "text/csv; charset=utf-8", Encoding.UTF8.GetBytes(ToCsv(document.RootElement))),
            Xlsx => new IntercompanyFileDto(name + "." + Xlsx, XlsxContentType, ToXlsx(document.RootElement)),
            _ => new IntercompanyFileDto(name + "." + Json, "application/json", Encoding.UTF8.GetBytes(package.Payload)),
        };
    }

    private static bool IsNumber(string value, out decimal number) =>
        decimal.TryParse(value, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out number);

    private static string CsvCell(string value)
    {
        // A text that a spreadsheet would run as a formula is kept as text.
        var guarded = value.Length > 0 && FormulaStarts.Contains(value[0], StringComparison.Ordinal) && !IsNumber(value, out _) ? "'" + value : value;
        return guarded.AsSpan().ContainsAny(Quoted) ? "\"" + guarded.Replace("\"", "\"\"", StringComparison.Ordinal) + "\"" : guarded;
    }

    private static string ToCsv(JsonElement payload)
    {
        var builder = new StringBuilder();
        foreach (var (name, rows) in IntercompanyPackageTables.Build(payload))
        {
            _ = builder.Append('#').Append(name).Append('\n');
            foreach (var row in rows)
            {
                _ = builder.AppendJoin(';', row.Select(CsvCell)).Append('\n');
            }

            _ = builder.Append('\n');
        }

        return builder.ToString();
    }

    private static object? XlsxCell(string value) => value.Contains('.', StringComparison.Ordinal) && IsNumber(value, out var number) ? number : value;

    private static byte[] ToXlsx(JsonElement payload)
    {
        var writer = new XlsxWorkbookWriter();
        foreach (var (name, rows) in IntercompanyPackageTables.Build(payload))
        {
            _ = writer.AddSheet(name, rows[0], [.. rows.Skip(1).Select(row => (IReadOnlyList<object?>)[.. row.Select(XlsxCell)])]);
        }

        return writer.ToArray();
    }
}
