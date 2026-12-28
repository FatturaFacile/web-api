// <copyright file="GovHeatmapCellDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>A cell of the risk heatmap.</summary>
/// <param name="Likelihood">The likelihood (1 to 5).</param>
/// <param name="Impact">The impact (1 to 5).</param>
/// <param name="Score">Likelihood times impact.</param>
/// <param name="Rating">The rating of the score.</param>
/// <param name="Count">The live risks in the cell.</param>
public sealed record GovHeatmapCellDto(
    int Likelihood,
    int Impact,
    int Score,
    string Rating,
    int Count);
