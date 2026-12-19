// <copyright file="RosterMatrixRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A row of the roster matrix: an employee, or a role or skill.</summary>
public sealed record RosterMatrixRowDto
{
    /// <summary>Gets the key of the row: the employee, the role or skill, or "none".</summary>
    public string Key { get; init; } = string.Empty;

    /// <summary>Gets the employee (rows by employee).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the name of the employee (rows by employee).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? EmployeeName { get; init; }

    /// <summary>Gets the role or skill (rows by role); null for the shifts that require none.</summary>
    public Guid? RoleOrSkillId { get; init; }

    /// <summary>Gets the contractual minutes of the period (rows by employee).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? ContractMinutes { get; init; }

    /// <summary>Gets the worked minutes of the assigned shifts.</summary>
    public int ScheduledMinutes { get; init; }

    /// <summary>Gets the scheduled against the contractual minutes in percent, or null without a contract (rows by employee).</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public decimal? UtilisationPercent { get; init; }

    /// <summary>Gets the estimated labour cost.</summary>
    public decimal LaborCost { get; init; }

    /// <summary>Gets the shifts per local day (yyyy-MM-dd).</summary>
    public IReadOnlyDictionary<string, IReadOnlyList<RosterAssignmentDto>> Cells { get; init; } = new Dictionary<string, IReadOnlyList<RosterAssignmentDto>>(StringComparer.Ordinal);
}
