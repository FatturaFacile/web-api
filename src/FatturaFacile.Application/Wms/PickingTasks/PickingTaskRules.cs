// <copyright file="PickingTaskRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// The rules of the pick execution.
/// </summary>
public static class PickingTaskRules
{
    /// <summary>The highest quantity of a pick.</summary>
    public const decimal MaxQuantity = 999_999_999m;

    /// <summary>Gets the wave statuses whose tasks are on the floor (listed).</summary>
    public static IReadOnlyList<string> FloorWaves { get; } =
    [
        WmsPickingWaveStatuses.Released,
        WmsPickingWaveStatuses.InProgress,
        WmsPickingWaveStatuses.PartiallyPicked,
        WmsPickingWaveStatuses.Picked,
        WmsPickingWaveStatuses.Packing,
        WmsPickingWaveStatuses.Completed,
    ];

    /// <summary>Gets the wave statuses goods can still be picked in.</summary>
    public static IReadOnlyList<string> PickableWaves { get; } =
    [
        WmsPickingWaveStatuses.Released,
        WmsPickingWaveStatuses.InProgress,
        WmsPickingWaveStatuses.PartiallyPicked,
    ];

    /// <summary>Gets the stop statuses that are still open.</summary>
    public static IReadOnlyList<string> OpenLines { get; } = [WmsPickingItemStatuses.Pending, WmsPickingItemStatuses.Skipped];

    /// <summary>Gets the scan steps of the guided sequence.</summary>
    public static IReadOnlyList<string> ScanSteps { get; } = ["location", "item", "slot"];
}
