// <copyright file="TaxReportFormats.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Tax;

/// <summary>
/// The output formats of the tax reports.
/// </summary>
public static class TaxReportFormats
{
    /// <summary>The CSV format.</summary>
    public const string Csv = "csv";

    private static readonly string[] All = ["json", Csv];

    /// <summary>Determines whether a format is accepted; absent means JSON.</summary>
    /// <param name="format">The format.</param>
    /// <returns><see langword="true"/> when accepted.</returns>
    public static bool IsValid(string? format) => format is null || All.Contains(format, StringComparer.Ordinal);
}
