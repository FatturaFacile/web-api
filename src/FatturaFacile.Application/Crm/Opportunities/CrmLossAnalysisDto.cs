// <copyright file="CrmLossAnalysisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>The analysis of the lost deals.</summary>
public sealed class CrmLossAnalysisDto
{
    /// <summary>Gets or sets the total lost.</summary>
    public CrmColumnTotalsDto TotalLost { get; set; } = new();

    /// <summary>Gets or sets the by reason.</summary>
    public IReadOnlyList<CrmLossBucketDto> ByReason { get; set; } = [];

    /// <summary>Gets or sets the by competitor.</summary>
    public IReadOnlyList<CrmLossBucketDto> ByCompetitor { get; set; } = [];
}
