// <copyright file="TaskAssignmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>A person assigned to a task.</summary>
public sealed record TaskAssignmentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the task.</summary>
    public Guid TaskId { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the role.</summary>
    public string? RoleDescription { get; init; }

    /// <summary>Gets the planned hours.</summary>
    public decimal AllocatedHours { get; init; }
}
