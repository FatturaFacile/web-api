// <copyright file="AssetAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Assignments;

/// <summary>The assignment of an asset to an employee, department, project or site (Laravel "AssetAssignmentResource").</summary>
public sealed record AssetAssignmentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the assignment number.</summary>
    public string AssignmentNumber { get; init; } = string.Empty;

    /// <summary>Gets the kind of assignee.</summary>
    public string AssigneeType { get; init; } = string.Empty;

    /// <summary>Gets the assignee.</summary>
    public Guid? AssigneeId { get; init; }

    /// <summary>Gets the name of the assignee.</summary>
    public string AssigneeName { get; init; } = string.Empty;

    /// <summary>Gets the department.</summary>
    public Guid? DepartmentId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the location.</summary>
    public Guid? LocationId { get; init; }

    /// <summary>Gets the date the assignment started.</summary>
    public DateOnly AssignedAt { get; init; }

    /// <summary>Gets the date the asset is expected back.</summary>
    public DateOnly? ExpectedReturnAt { get; init; }

    /// <summary>Gets the date the asset came back.</summary>
    public DateOnly? ReturnedAt { get; init; }

    /// <summary>Gets the status: active or returned.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
