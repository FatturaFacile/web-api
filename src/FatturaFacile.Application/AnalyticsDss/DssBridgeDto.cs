// <copyright file="DssBridgeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The variance bridge.</summary>
public sealed record DssBridgeDto
{
    /// <summary>Gets the reporting currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the baseline.</summary>
    public required DssBaselineDto Baseline { get; init; }

    /// <summary>Gets what the volume is measured by: invoice_items or unit_fallback.</summary>
    public string VolumeBasis { get; init; } = string.Empty;

    /// <summary>Gets the EBITDA bridge.</summary>
    public IReadOnlyList<DssBridgeStepDto> EbitdaBridge { get; init; } = [];

    /// <summary>Gets the revenue bridge.</summary>
    public IReadOnlyList<DssBridgeStepDto> RevenueBridge { get; init; } = [];

    /// <summary>Gets the summary.</summary>
    public required IReadOnlyDictionary<string, decimal> Summary { get; init; }

    /// <summary>Gets the change per income statement line.</summary>
    public required IReadOnlyDictionary<string, DssLineVarianceDto> LineVariances { get; init; }
}
