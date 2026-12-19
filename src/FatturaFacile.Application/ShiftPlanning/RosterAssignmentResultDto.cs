// <copyright file="RosterAssignmentResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A saved or claimed shift with the findings that did not refuse it.</summary>
public sealed record RosterAssignmentResultDto
{
    /// <summary>Gets the shift.</summary>
    public RosterAssignmentDto Assignment { get; init; } = new();

    /// <summary>Gets the warnings of the compliance rules.</summary>
    public IReadOnlyList<RosterIssue> Warnings { get; init; } = [];

    /// <summary>Gets the recalculated labour cost; null for an employee.</summary>
    public decimal? EstimatedLaborCost { get; init; }
}
