// <copyright file="PosSyncResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The outcome of a synchronisation.</summary>
/// <param name="Results">The sales.</param>
/// <param name="CashMovementResults">The drawer movements.</param>
/// <param name="OrdersTotal">The sales received.</param>
/// <param name="OrdersSynced">The sales stored.</param>
public sealed record PosSyncResultDto(IReadOnlyList<PosSyncOrderResultDto> Results, IReadOnlyList<PosSyncMovementResultDto> CashMovementResults, int OrdersTotal, int OrdersSynced);
