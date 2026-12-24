// <copyright file="PeriodicSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MultiCountryTaxEngine;

/// <summary>The periodic tax and ViDA DRR summary.</summary>
public sealed class PeriodicSummaryDto
{
    /// <summary>Gets or sets the OSS totals by country.</summary>
    public IReadOnlyList<OssCountryBreakdownDto> OssCountryBreakdown { get; set; } = [];

    /// <summary>Gets or sets the records, latest supply first.</summary>
    public IReadOnlyList<ViDaDrrSubmissionDto> VidaDrrSubmissions { get; set; } = [];

    /// <summary>Gets or sets the totals.</summary>
    public PeriodicTotalsDto Totals { get; set; } = new();
}
