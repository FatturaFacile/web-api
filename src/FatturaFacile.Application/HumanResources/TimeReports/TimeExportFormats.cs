// <copyright file="TimeExportFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>The formats of the legal working time export.</summary>
public static class TimeExportFormats
{
    /// <summary>The Italian Libro Unico del Lavoro (Zucchetti compatible) CSV.</summary>
    public const string LulCsv = "lul_csv";

    /// <summary>The Swiss SECO CSV (art. 46 LL, art. 73 OLL 1).</summary>
    public const string SecoCsv = "seco_csv";

    /// <summary>Gets every format.</summary>
    public static IReadOnlyList<string> All { get; } = [LulCsv, SecoCsv];
}
