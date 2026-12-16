// <copyright file="GetWmsCountSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.InventoryCounts;

/// <summary>
/// Reads the variance summary of a count session ("GET /api/v1/wms/inventory-counts/{id}/summary").
/// </summary>
/// <param name="Id">The session.</param>
/// <param name="Reveal">Whether a supervisor asks for the system quantities of a blind session.</param>
public sealed record GetWmsCountSummaryQuery(Guid Id, string? Reveal) : IQuery<WmsCountSummaryDto>;
