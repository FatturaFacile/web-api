// <copyright file="SlottingRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// A slotting rule (Laravel "SlottingRuleResource").
/// </summary>
/// <param name="Id">The rule.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Name">The name.</param>
/// <param name="AbcClass">The ABC class the rule applies to.</param>
/// <param name="MinVelocity">The lowest velocity the rule applies to.</param>
/// <param name="MaxVelocity">The highest velocity the rule applies to.</param>
/// <param name="TargetBinType">The bin type the rule sends items to.</param>
/// <param name="TargetZoneId">The zone the rule sends items to.</param>
/// <param name="Priority">The priority of the rule.</param>
/// <param name="IsActive">Whether the rule is used.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Warehouse">The warehouse summary.</param>
/// <param name="CreatedAt">When the rule was created.</param>
/// <param name="UpdatedAt">When the rule was last changed.</param>
public sealed record SlottingRuleDto(
    Guid Id,
    Guid WarehouseId,
    string Name,
    string? AbcClass,
    decimal? MinVelocity,
    decimal? MaxVelocity,
    string TargetBinType,
    Guid? TargetZoneId,
    int Priority,
    bool IsActive,
    string? Notes,
    WmsRefDto? Warehouse,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
