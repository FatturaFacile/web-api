// <copyright file="ScanEventContext.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning;

/// <summary>
/// Where a scan came from.
/// </summary>
/// <param name="Workflow">The flow.</param>
/// <param name="Operation">The operation.</param>
/// <param name="StartedAt">The timestamp taken when processing started.</param>
/// <param name="Step">The step.</param>
/// <param name="DeviceUid">The device.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="ClientEventUuid">The client event.</param>
/// <param name="ScannedAt">When the code was scanned.</param>
public sealed record ScanEventContext(
    string Workflow,
    string Operation,
    long StartedAt,
    string? Step = null,
    string? DeviceUid = null,
    Guid? WarehouseId = null,
    string? ClientEventUuid = null,
    DateTime? ScannedAt = null);
