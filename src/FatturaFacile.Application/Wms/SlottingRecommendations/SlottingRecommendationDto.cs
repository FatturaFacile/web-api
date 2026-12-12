// <copyright file="SlottingRecommendationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// A proposal to move an item to a better bin (Laravel "SlottingRecommendationResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="StockItemId">The stock item to move.</param>
/// <param name="SlottingRuleId">The slotting rule that chose the target.</param>
/// <param name="AbcClass">The velocity class of the item.</param>
/// <param name="Velocity">The picks per day over the period.</param>
/// <param name="PeriodDays">The days analysed.</param>
/// <param name="FromBinId">The bin that holds most of the item.</param>
/// <param name="ToBinId">The bin to move the item to.</param>
/// <param name="TargetBinType">The type of bin the item belongs in.</param>
/// <param name="Status">The status.</param>
/// <param name="TaskId">The move task an accepted recommendation created.</param>
/// <param name="DecidedAt">When the recommendation was decided.</param>
/// <param name="Reason">The explanation.</param>
/// <param name="StockItem">The stock item summary.</param>
/// <param name="FromBin">The source bin summary.</param>
/// <param name="ToBin">The target bin summary.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was last changed.</param>
public sealed record SlottingRecommendationDto(
    Guid Id,
    Guid WarehouseId,
    Guid StockItemId,
    Guid? SlottingRuleId,
    string AbcClass,
    decimal Velocity,
    int PeriodDays,
    Guid? FromBinId,
    Guid ToBinId,
    string TargetBinType,
    string Status,
    Guid? TaskId,
    DateTime? DecidedAt,
    string? Reason,
    SlottingItemDto? StockItem,
    SlottingBinDto? FromBin,
    SlottingBinDto? ToBin,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
