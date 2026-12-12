// <copyright file="PickWaveDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Inventory.Waves;

/// <summary>
/// A picking wave (the legacy "WmsPickWave"). The list shows the pick lists as references, the other routes as full pick lists.
/// </summary>
/// <param name="Id">The wave.</param>
/// <param name="WaveNumber">The wave number.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Status">The status: "released", "completed" or "cancelled".</param>
/// <param name="StagingBinId">The staging bin.</param>
/// <param name="AssignedPickerUserId">The picker.</param>
/// <param name="Shortages">What the warehouse could not cover.</param>
/// <param name="ReleasedAt">When it was released.</param>
/// <param name="CompletedAt">When it was completed or cancelled.</param>
/// <param name="PickLists">The pick lists.</param>
public sealed record PickWaveDto(
    Guid Id,
    string WaveNumber,
    Guid WarehouseId,
    string Status,
    Guid StagingBinId,
    Guid? AssignedPickerUserId,
    JsonElement Shortages,
    DateTime? ReleasedAt,
    DateTime? CompletedAt,
    IReadOnlyList<object> PickLists);
