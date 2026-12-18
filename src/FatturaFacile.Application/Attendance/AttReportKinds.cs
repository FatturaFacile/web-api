// <copyright file="AttReportKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The kinds of inspection report and the formats they are written in.</summary>
public static class AttReportKinds
{
    /// <summary>The audit of the days of one labour law.</summary>
    public const string Audit = "audit";

    /// <summary>The monthly attendance matrix of Italy (Libro Unico del Lavoro).</summary>
    public const string Lul = "lul_monthly_matrix";

    /// <summary>The SECO inspection audit of Switzerland (OLL 1).</summary>
    public const string Seco = "seco_oll1_audit";

    /// <summary>Comma separated values.</summary>
    public const string Csv = "csv";

    /// <summary>An Excel workbook.</summary>
    public const string Xlsx = "xlsx";

    /// <summary>JSON.</summary>
    public const string Json = "json";

    /// <summary>A printable PDF.</summary>
    public const string Pdf = "pdf";

    /// <summary>The longest period of a report, in days.</summary>
    public const int MaximumRangeDays = 366;

    /// <summary>Gets the formats.</summary>
    public static IReadOnlyList<string> Formats { get; } = [Csv, Xlsx, Json, Pdf];
}
