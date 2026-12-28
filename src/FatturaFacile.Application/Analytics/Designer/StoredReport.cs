// <copyright file="StoredReport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Analytics;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>Reads the stored definition of a saved report back.</summary>
public static class StoredReport
{
    /// <summary>The definition of a saved report.</summary>
    /// <param name="report">The report.</param>
    /// <returns>The definition.</returns>
    public static ReportDocument Document(DesignedReport report)
    {
        ArgumentNullException.ThrowIfNull(report);
        return new ReportDocument(
            report.Dataset,
            Read(report.SpecJson),
            Read(report.PivotJson),
            Read(report.CalculatedFieldsJson),
            Read(report.FormattingJson),
            Read(report.ChartJson));
    }

    private static JsonElement? Read(string? json)
    {
        if (json is null)
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }
}
