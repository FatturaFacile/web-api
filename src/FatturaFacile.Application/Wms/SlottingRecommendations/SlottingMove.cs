// <copyright file="SlottingMove.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// A move the slotting analysis proposes.
/// </summary>
/// <param name="StockItemId">The stock item to move.</param>
/// <param name="RuleId">The slotting rule that chose the target, if any.</param>
/// <param name="AbcClass">The velocity class of the item.</param>
/// <param name="Velocity">The picks per day.</param>
/// <param name="FromBinId">The bin that holds most of the item.</param>
/// <param name="FromBinType">The type of that bin.</param>
/// <param name="ToBinId">The bin to move the item to.</param>
/// <param name="TargetBinType">The type of bin the item belongs in.</param>
public sealed record SlottingMove(Guid StockItemId, Guid? RuleId, string AbcClass, decimal Velocity, Guid FromBinId, string FromBinType, Guid ToBinId, string TargetBinType);
