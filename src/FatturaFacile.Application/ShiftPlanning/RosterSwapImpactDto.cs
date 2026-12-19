// <copyright file="RosterSwapImpactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>What a swap waiting for the manager changes for the two employees.</summary>
public sealed record RosterSwapImpactDto
{
    /// <summary>Gets the offered shift in the hands of the colleague.</summary>
    public RosterSwapSideDto PeerTakesOfferedShift { get; init; } = new();

    /// <summary>Gets the shift received in exchange in the hands of the requester; null for a one-way swap.</summary>
    public RosterSwapSideDto? RequesterTakesCounterShift { get; init; }

    /// <summary>Gets a value indicating whether the swap can be approved.</summary>
    public bool CanApprove { get; init; }
}
