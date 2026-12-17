// <copyright file="TaskDependencyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Tasks;

/// <summary>A predecessor link of a task.</summary>
public sealed record TaskDependencyDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the predecessor.</summary>
    public Guid PredecessorTaskId { get; init; }

    /// <summary>Gets the successor.</summary>
    public Guid SuccessorTaskId { get; init; }

    /// <summary>Gets the type of link.</summary>
    public string DependencyType { get; init; } = string.Empty;

    /// <summary>Gets the lag in days.</summary>
    public int LagDays { get; init; }
}
