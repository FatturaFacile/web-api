// <copyright file="PickingWaveDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Wms.Common;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>A picking wave; the orders, tasks and locations come only with the detail.</summary>
public sealed record PickingWaveDto
{
    /// <summary>Gets the wave.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; init; }

    /// <summary>Gets the document number.</summary>
    public string WaveNumber { get; init; } = string.Empty;

    /// <summary>Gets the wave rule.</summary>
    public Guid? RuleId { get; init; }

    /// <summary>Gets the strategy.</summary>
    public string Strategy { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the cart.</summary>
    public Guid? CartId { get; init; }

    /// <summary>Gets the staging bin.</summary>
    public Guid StagingBinId { get; init; }

    /// <summary>Gets the order cut-off.</summary>
    public DateTime? CutoffAt { get; init; }

    /// <summary>Gets the planned start.</summary>
    public DateTime? PlannedStartAt { get; init; }

    /// <summary>Gets when it was released.</summary>
    public DateTime? ReleasedAt { get; init; }

    /// <summary>Gets when picking started.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets when it was finished or cancelled.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the number of orders.</summary>
    public int TotalOrders { get; init; }

    /// <summary>Gets the number of stops.</summary>
    public int TotalLines { get; init; }

    /// <summary>Gets the units.</summary>
    public decimal TotalUnits { get; init; }

    /// <summary>Gets the weight.</summary>
    public decimal TotalWeightKg { get; init; }

    /// <summary>Gets the units picked.</summary>
    public decimal UnitsPicked { get; init; }

    /// <summary>Gets the routed walk.</summary>
    public decimal EstimatedWalkDistanceMeters { get; init; }

    /// <summary>Gets the walk order by order.</summary>
    public decimal BaselineWalkDistanceMeters { get; init; }

    /// <summary>Gets the share saved.</summary>
    public decimal DistanceSavedPercent { get; init; }

    /// <summary>Gets the operator.</summary>
    public Guid? AssignedUserId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets the warehouse reference.</summary>
    public WmsRefDto? Warehouse { get; init; }

    /// <summary>Gets the code of the cart.</summary>
    public string? CartCode { get; init; }

    /// <summary>Gets when it was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when it was last changed.</summary>
    public DateTime? UpdatedAt { get; init; }

    /// <summary>Gets the orders.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<PickingWaveOrderDto>? Orders { get; init; }

    /// <summary>Gets the tasks in hand-off order.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<PickingWaveTaskDto>? Tasks { get; init; }

    /// <summary>Gets the floor positions of the bins.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<PickingWaveLocationDto>? Locations { get; init; }
}
