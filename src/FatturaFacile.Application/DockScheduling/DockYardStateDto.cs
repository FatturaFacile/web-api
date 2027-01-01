// <copyright file="DockYardStateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The yard movement of a booking.</summary>
/// <param name="AssignedWaitingBay">The assigned waiting bay.</param>
/// <param name="AssignedDockId">The assigned dock id.</param>
/// <param name="GateCheckInAt">The gate check in at.</param>
/// <param name="CalledToDockAt">The called to dock at.</param>
/// <param name="DockArrivedAt">The dock arrived at.</param>
/// <param name="GateExitAt">The gate exit at.</param>
public sealed record DockYardStateDto(
    string? AssignedWaitingBay, Guid? AssignedDockId, DateTime? GateCheckInAt, DateTime? CalledToDockAt, DateTime? DockArrivedAt, DateTime? GateExitAt);
