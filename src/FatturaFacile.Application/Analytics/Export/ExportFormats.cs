// <copyright file="ExportFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Analytics.Export;

/// <summary>The formats of a report export.</summary>
public static class ExportFormats
{
    /// <summary>Comma separated.</summary>
    public const string Csv = "csv";

    /// <summary>Semicolons and a byte order mark, for Excel.</summary>
    public const string ExcelCsv = "excel_csv";

    /// <summary>A workbook.</summary>
    public const string Xlsx = "xlsx";

    /// <summary>A document.</summary>
    public const string Pdf = "pdf";

    /// <summary>Metadata, columns, rows and totals.</summary>
    public const string Json = "json";

    /// <summary>Gets all of them.</summary>
    public static IReadOnlyList<string> All { get; } = [Csv, ExcelCsv, Xlsx, Pdf, Json];

    /// <summary>Gets the regional locales.</summary>
    public static IReadOnlyList<string> Locales { get; } = ["it-CH", "de-CH", "fr-CH", "it-IT", "en"];
}
