// <copyright file="SemanticCatalogDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Analytics.Designer;
using FatturaFacile.Application.Analytics.Export;
using FatturaFacile.Application.Analytics.Pivot;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>The datasets and the options of the designer.</summary>
/// <param name="Datasets">The datasets.</param>
public sealed record SemanticCatalogDto(IReadOnlyList<SemanticDatasetDto> Datasets)
{
    /// <summary>Gets the ways conditions are combined.</summary>
    public IReadOnlyList<string> FilterLogic { get; } = ["and", "or"];

    /// <summary>Gets the deepest nesting of conditions.</summary>
    public int FilterMaxDepth { get; } = FilterParser.MaxDepth;

    /// <summary>Gets the operators of a condition on a measure.</summary>
    public IReadOnlyList<string> MeasureOperators { get; } = SemanticFieldTypes.MeasureOperators;

    /// <summary>Gets the date granularities.</summary>
    public IReadOnlyList<string> Granularities { get; } = SemanticFieldTypes.Granularities;

    /// <summary>Gets the period presets.</summary>
    public IReadOnlyList<string> PeriodPresets { get; } = ReportSpecParser.Presets;

    /// <summary>Gets the most groupings.</summary>
    public int MaxDimensions { get; } = ReportSpecParser.MaxDimensions;

    /// <summary>Gets the most measures.</summary>
    public int MaxMeasures { get; } = ReportSpecParser.MaxMeasures;

    /// <summary>Gets the export formats.</summary>
    public IReadOnlyList<string> Formats { get; } = ExportFormats.All;

    /// <summary>Gets the export locales.</summary>
    public IReadOnlyList<string> Locales { get; } = ExportFormats.Locales;

    /// <summary>Gets the chart types.</summary>
    public IReadOnlyList<string> ChartTypes { get; } = PivotDefinitionParser.ChartTypes;

    /// <summary>Gets the formatting operators.</summary>
    public IReadOnlyList<string> FormattingOperators { get; } = PivotDefinitionParser.Operators;

    /// <summary>Gets the background colors.</summary>
    public IReadOnlyList<string> BackgroundTokens { get; } = PivotDefinitionParser.Backgrounds;

    /// <summary>Gets the text colors.</summary>
    public IReadOnlyList<string> TextTokens { get; } = PivotDefinitionParser.Texts;

    /// <summary>Gets the calculated measure options.</summary>
    public CalculatedOptionsDto Calculated { get; } = new(FormulaParser.Functions, CalculatedFields.Formats, CalculatedFields.MaxFields);

    /// <summary>Gets who may see a report.</summary>
    public IReadOnlyList<string> Visibilities { get; } = ReportVisibilities.All;

    /// <summary>Gets the delivery channels of schedules.</summary>
    public IReadOnlyList<string> DeliveryChannels { get; } = ["email", "telegram", "dms", "webhook", "sftp"];

    /// <summary>Gets the modes of schedules.</summary>
    public IReadOnlyList<string> ScheduleModes { get; } = ["daily", "weekly", "monthly", "cron"];
}
