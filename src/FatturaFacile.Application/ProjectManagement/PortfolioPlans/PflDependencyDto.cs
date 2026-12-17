// <copyright file="PflDependencyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>A link between WBS nodes.</summary>
public sealed record PflDependencyDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the predecessor.</summary>
    public Guid PredecessorNodeId { get; init; }

    /// <summary>Gets the successor.</summary>
    public Guid SuccessorNodeId { get; init; }

    /// <summary>Gets the type.</summary>
    public string DependencyType { get; init; } = string.Empty;

    /// <summary>Gets the lag in days.</summary>
    public int LagDays { get; init; }
}
