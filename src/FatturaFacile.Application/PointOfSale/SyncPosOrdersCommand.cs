// <copyright file="SyncPosOrdersCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Replays what a till queued while offline.</summary>
/// <param name="Orders">The sales.</param>
/// <param name="CashMovements">The drawer movements.</param>
public sealed record SyncPosOrdersCommand(IReadOnlyList<PosOrderInput>? Orders, IReadOnlyList<PosSyncMovementInput>? CashMovements) : IRequest<PosSyncResultDto>;
