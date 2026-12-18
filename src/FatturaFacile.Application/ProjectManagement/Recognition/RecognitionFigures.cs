// <copyright file="RecognitionFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Recognition;

/// <summary>The revenue and cost of revenue a recognition method recognises for a project now.</summary>
/// <param name="Ratio">The completion ratio, from 0 to 1.</param>
/// <param name="Revenue">The cumulative revenue.</param>
/// <param name="CostOfRevenue">The cumulative cost of revenue.</param>
/// <param name="EstimatedTotalCost">The estimated total cost: the larger of the budget at completion and the actual cost.</param>
public readonly record struct RecognitionFigures(decimal Ratio, decimal Revenue, decimal CostOfRevenue, decimal EstimatedTotalCost);
