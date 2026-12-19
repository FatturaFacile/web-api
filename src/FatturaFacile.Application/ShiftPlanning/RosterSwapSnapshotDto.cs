// <copyright file="RosterSwapSnapshotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The findings and the cost of a shift in the hands of one employee.</summary>
public sealed record RosterSwapSnapshotDto
{
    /// <summary>Gets the findings of the rules.</summary>
    public IReadOnlyList<RosterIssue> ComplianceWarnings { get; init; } = [];

    /// <summary>Gets the estimated labour cost.</summary>
    public decimal EstimatedLaborCost { get; init; }
}
