// <copyright file="WaveRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// A wave rule (Laravel "WaveRuleResource").
/// </summary>
/// <param name="Id">The rule.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Name">The name.</param>
/// <param name="MinPriority">The lowest task priority the rule picks up.</param>
/// <param name="DueWithinHours">The due window of the tasks, in hours.</param>
/// <param name="ReferencePrefix">The prefix of the task references.</param>
/// <param name="MinTasks">The fewest tasks a wave needs.</param>
/// <param name="MaxTasks">The most tasks a wave takes.</param>
/// <param name="Priority">The priority of the rule.</param>
/// <param name="IsActive">Whether the rule is used.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Warehouse">The warehouse summary.</param>
/// <param name="CreatedAt">When the rule was created.</param>
/// <param name="UpdatedAt">When the rule was last changed.</param>
public sealed record WaveRuleDto(
    Guid Id,
    Guid WarehouseId,
    string Name,
    int? MinPriority,
    int? DueWithinHours,
    string? ReferencePrefix,
    int MinTasks,
    int MaxTasks,
    int Priority,
    bool IsActive,
    string? Notes,
    WmsRefDto? Warehouse,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
