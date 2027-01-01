// <copyright file="CrmMoveResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>A moved deal with the totals of the columns it touched.</summary>
public sealed class CrmMoveResultDto
{
    /// <summary>Gets or sets the opportunity.</summary>
    public CrmOpportunityDto Opportunity { get; set; } = new();

    /// <summary>Gets or sets the stage totals.</summary>
    public IReadOnlyDictionary<string, CrmColumnTotalsDto> StageTotals { get; set; } = new Dictionary<string, CrmColumnTotalsDto>(StringComparer.Ordinal);
}
