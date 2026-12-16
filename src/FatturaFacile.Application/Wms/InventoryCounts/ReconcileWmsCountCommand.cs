// <copyright file="ReconcileWmsCountCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.InventoryCounts;

/// <summary>
/// Approves a count session and posts the differences as a stock adjustment ("POST /api/v1/wms/inventory-counts/{id}/reconcile").
/// </summary>
/// <param name="Id">The session.</param>
public sealed record ReconcileWmsCountCommand(Guid Id) : ICommand<WmsCountReconciledDto>;
