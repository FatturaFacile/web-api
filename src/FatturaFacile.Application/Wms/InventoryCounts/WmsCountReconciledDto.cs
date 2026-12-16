// <copyright file="WmsCountReconciledDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.InventoryCounts;

/// <summary>
/// The stock adjustment a count session posted.
/// </summary>
/// <param name="AdjustmentId">The adjustment.</param>
/// <param name="SessionId">The session.</param>
public sealed record WmsCountReconciledDto(Guid AdjustmentId, Guid SessionId);
