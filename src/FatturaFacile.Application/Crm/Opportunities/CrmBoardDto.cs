// <copyright file="CrmBoardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Pipelines;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>The sales board of a pipeline.</summary>
public sealed class CrmBoardDto
{
    /// <summary>Gets or sets the pipeline.</summary>
    public CrmPipelineDto Pipeline { get; set; } = new();

    /// <summary>Gets or sets the columns.</summary>
    public IReadOnlyList<CrmBoardColumnDto> Columns { get; set; } = [];

    /// <summary>Gets or sets the totals.</summary>
    public CrmColumnTotalsDto Totals { get; set; } = new();
}
