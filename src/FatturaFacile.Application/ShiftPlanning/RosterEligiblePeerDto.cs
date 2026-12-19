// <copyright file="RosterEligiblePeerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A colleague who could take a shift without breaking a blocking rule.</summary>
public sealed record RosterEligiblePeerDto
{
    /// <summary>Gets the colleague.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the full name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the warnings the colleague would get.</summary>
    public IReadOnlyList<RosterIssue> Warnings { get; init; } = [];

    /// <summary>Gets the upcoming shifts of the colleague, for a one-to-one exchange.</summary>
    public IReadOnlyList<RosterPeerShiftDto> Shifts { get; init; } = [];
}
