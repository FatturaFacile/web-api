// <copyright file="CrmBoardColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Pipelines;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>A column of the sales board.</summary>
public sealed class CrmBoardColumnDto
{
    /// <summary>Gets or sets the stage.</summary>
    public CrmStageDto Stage { get; set; } = new();

    /// <summary>Gets or sets the totals.</summary>
    public CrmColumnTotalsDto Totals { get; set; } = new();

    /// <summary>Gets or sets the opportunities.</summary>
    public IReadOnlyList<CrmOpportunityDto> Opportunities { get; set; } = [];
}
