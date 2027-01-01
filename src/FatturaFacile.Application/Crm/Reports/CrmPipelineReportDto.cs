// <copyright file="CrmPipelineReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>The open deals by stage and by owner.</summary>
/// <param name="ByStage">The stages.</param>
/// <param name="ByOwner">The owners.</param>
/// <param name="Totals">All open deals.</param>
public sealed record CrmPipelineReportDto(
    IReadOnlyList<CrmPipelineStageRowDto> ByStage,
    IReadOnlyList<CrmPipelineOwnerRowDto> ByOwner,
    CrmPipelineTotalsDto Totals);
