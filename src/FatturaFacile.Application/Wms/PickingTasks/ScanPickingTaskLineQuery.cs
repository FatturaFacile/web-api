// <copyright file="ScanPickingTaskLineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingTasks;

/// <summary>
/// Checks one scan of the guided sequence of a stop ("POST /api/v1/wms/picking/task-lines/{id}/scan"); nothing is changed.
/// </summary>
/// <param name="LineId">The stop.</param>
public sealed record ScanPickingTaskLineQuery(Guid LineId) : IQuery<PickingScanResultDto>
{
    /// <summary>Gets the step: location, item or slot.</summary>
    public Optional<string?> Step { get; init; }

    /// <summary>Gets the scanned text.</summary>
    public Optional<string?> Barcode { get; init; }
}
