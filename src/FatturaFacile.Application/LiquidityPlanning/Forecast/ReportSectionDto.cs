// <copyright file="ReportSectionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LiquidityPlanning.Forecast;

/// <summary>A section of the EBA aligned report.</summary>
public sealed record ReportSectionDto
{
    /// <summary>Gets the section.</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the title.</summary>
    public string TitleKey { get; init; } = string.Empty;

    /// <summary>Gets ok, watch or critical.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the translation key of the summary.</summary>
    public string SummaryKey { get; init; } = string.Empty;

    /// <summary>Gets the values that fill the summary.</summary>
    public IReadOnlyDictionary<string, string> Params { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);
}
