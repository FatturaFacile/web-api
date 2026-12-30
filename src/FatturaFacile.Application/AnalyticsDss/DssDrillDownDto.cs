// <copyright file="DssDrillDownDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>A page of the records behind an indicator.</summary>
public sealed record DssDrillDownDto
{
    /// <summary>Gets the metric.</summary>
    public string Metric { get; init; } = string.Empty;

    /// <summary>Gets the reporting currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the records of the page.</summary>
    public IReadOnlyList<DssDrillRecordDto> Data { get; init; } = [];

    /// <summary>Gets the page.</summary>
    public required DssPaginationDto Pagination { get; init; }

    /// <summary>Gets the amount of all records.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the links.</summary>
    public required DssDrillLinksDto Links { get; init; }
}
