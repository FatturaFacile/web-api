// <copyright file="OutboundTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The totals of the outbound queue of the dashboard.
/// </summary>
/// <param name="AwaitingWave">The sales orders ready to be picked that no wave or pick list covers.</param>
/// <param name="AwaitingPick">The orders of an active wave still to be picked.</param>
/// <param name="AwaitingPack">The orders picked and still to be packed.</param>
/// <param name="AwaitingShip">The shipments not dispatched yet.</param>
public sealed record OutboundTotalsDto(int AwaitingWave, int AwaitingPick, int AwaitingPack, int AwaitingShip);
