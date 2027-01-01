// <copyright file="CrmPipelineStageRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>The open deals of a stage.</summary>
/// <param name="StageId">The stage.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Probability">The default probability.</param>
/// <param name="Opportunities">The number of deals.</param>
/// <param name="Amount">The amount.</param>
/// <param name="WeightedAmount">The amount weighted by probability.</param>
public sealed record CrmPipelineStageRowDto(Guid StageId, string Code, string Name, decimal Probability, int Opportunities, string Amount, string WeightedAmount);
