// <copyright file="PickingTaskDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>A pick task: the stops one operator walks; the stops come only with the detail.</summary>
public sealed record PickingTaskDto
{
    /// <summary>Gets the task.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the wave.</summary>
    public Guid PickingWaveId { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid WarehouseId { get; init; }

    /// <summary>Gets the zone.</summary>
    public Guid? ZoneId { get; init; }

    /// <summary>Gets the hand-off sequence.</summary>
    public int HandoffSequence { get; init; }

    /// <summary>Gets the operator.</summary>
    public Guid? AssignedUserId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the number of stops.</summary>
    public int TotalLines { get; init; }

    /// <summary>Gets the routed walk in meters.</summary>
    public decimal EstimatedWalkDistanceMeters { get; init; }

    /// <summary>Gets when the task started.</summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>Gets when the task was done.</summary>
    public DateTime? CompletedAt { get; init; }

    /// <summary>Gets the wave of the task.</summary>
    public PickingTaskWaveDto? Wave { get; init; }

    /// <summary>Gets the stops, in walk order.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<PickingTaskLineDto>? Lines { get; init; }
}
