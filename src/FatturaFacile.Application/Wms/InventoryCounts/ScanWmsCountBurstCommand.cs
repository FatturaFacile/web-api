// <copyright file="ScanWmsCountBurstCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.Scanning.Sync;

namespace FatturaFacile.Application.Wms.InventoryCounts;

/// <summary>
/// Applies a burst of scans to an open count session ("POST /api/v1/wms/inventory-counts/{id}/scan-burst").
/// </summary>
/// <param name="SessionId">The count session.</param>
/// <param name="Body">The burst.</param>
public sealed record ScanWmsCountBurstCommand(Guid SessionId, ScanBurstBody Body) : ICommand<ScanSubmitResultDto>;
