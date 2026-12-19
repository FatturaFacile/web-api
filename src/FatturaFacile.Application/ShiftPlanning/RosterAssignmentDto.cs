// <copyright file="RosterAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A shift of a roster period.</summary>
public sealed record RosterAssignmentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the roster period.</summary>
    public Guid RosterSchedulePeriodId { get; init; }

    /// <summary>Gets the employee, or null for an open shift.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets a value indicating whether the shift has no employee.</summary>
    public bool IsOpen { get; init; }

    /// <summary>Gets the local day.</summary>
    public DateOnly ShiftDate { get; init; }

    /// <summary>Gets the template.</summary>
    public Guid ShiftTemplateId { get; init; }

    /// <summary>Gets the template as shown on the shift.</summary>
    public RosterTemplateRefDto? Template { get; init; }

    /// <summary>Gets the start (UTC).</summary>
    public DateTime StartAt { get; init; }

    /// <summary>Gets the end (UTC).</summary>
    public DateTime EndAt { get; init; }

    /// <summary>Gets the role or skill the shift requires.</summary>
    public Guid? RequiredRoleOrSkillId { get; init; }

    /// <summary>Gets the estimated labour cost; employees never see it.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? EstimatedLaborCost { get; init; }

    /// <summary>Gets the supplements of the shift.</summary>
    public RosterSurcharges SurchargeBreakdown { get; init; } = RosterSurcharges.None();

    /// <summary>Gets the findings of the compliance rules.</summary>
    public IReadOnlyList<RosterIssue> ComplianceWarnings { get; init; } = [];

    /// <summary>Gets a value indicating whether a finding is blocking.</summary>
    public bool HasBlockingIssue { get; init; }

    /// <summary>Gets what would be flagged when the employee claims the shift (open shifts only).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<RosterIssue>? ClaimWarnings { get; init; }

    /// <summary>Gets the name of the employee (cells of the roster matrix by role only).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EmployeeName { get; init; }
}
