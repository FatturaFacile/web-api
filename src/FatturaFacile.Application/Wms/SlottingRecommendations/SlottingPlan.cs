// <copyright file="SlottingPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// The result of the slotting analysis of a warehouse.
/// </summary>
/// <param name="Moves">The proposed moves, in the order of the velocity ranking.</param>
/// <param name="AnalysedItems">The stocked items analysed.</param>
/// <param name="WithoutFreeBin">The items that need a move but found no free bin.</param>
public sealed record SlottingPlan(IReadOnlyList<SlottingMove> Moves, int AnalysedItems, int WithoutFreeBin);
