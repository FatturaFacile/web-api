// <copyright file="CustomsControlListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>What arrived on a day and the retrieval runs of that day.</summary>
/// <param name="Date">The day.</param>
/// <param name="Summary">The totals.</param>
/// <param name="Decisions">The decisions.</param>
/// <param name="Runs">The runs.</param>
public sealed record CustomsControlListDto(DateOnly Date, CustomsControlListSummaryDto Summary, IReadOnlyList<CustomsControlListRowDto> Decisions, IReadOnlyList<CustomsRetrievalRunDto> Runs);
