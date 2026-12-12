// <copyright file="SlottingProposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// What the slotting analysis found about an item and where it should go.
/// </summary>
/// <param name="AbcClass">The velocity class of the item ("A", "B" or "C").</param>
/// <param name="Velocity">The picks per day over the period.</param>
/// <param name="PeriodDays">The days analysed.</param>
/// <param name="SlottingRuleId">The slotting rule that chose the target, if any.</param>
/// <param name="FromBinId">The bin that holds most of the item now.</param>
/// <param name="TargetBinType">The type of bin the item belongs in.</param>
/// <param name="Reason">The explanation shown to the user.</param>
public sealed record SlottingProposal(string AbcClass, decimal Velocity, int PeriodDays, Guid? SlottingRuleId, Guid? FromBinId, string TargetBinType, string? Reason);
