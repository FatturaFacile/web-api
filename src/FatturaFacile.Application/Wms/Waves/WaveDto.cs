// <copyright file="WaveDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// A wave of WMS pick tasks (Laravel "WaveResource").
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="WaveRuleId">The wave rule that planned the wave.</param>
/// <param name="Number">The wave number.</param>
/// <param name="Status">The status.</param>
/// <param name="TaskCount">The tasks the wave held when it was planned.</param>
/// <param name="ReleasedAt">When the wave was released.</param>
/// <param name="CompletedAt">When the wave was completed.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Warehouse">The warehouse summary.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was last changed.</param>
public sealed record WaveDto(
    Guid Id,
    Guid WarehouseId,
    Guid? WaveRuleId,
    string Number,
    string Status,
    int TaskCount,
    DateTime? ReleasedAt,
    DateTime? CompletedAt,
    string? Notes,
    WmsRefDto? Warehouse,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
