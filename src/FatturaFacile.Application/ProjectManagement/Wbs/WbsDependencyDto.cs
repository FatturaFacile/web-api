// <copyright file="WbsDependencyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>A link between two WBS nodes.</summary>
public sealed record WbsDependencyDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the predecessor.</summary>
    public Guid PredecessorNodeId { get; init; }

    /// <summary>Gets the successor.</summary>
    public Guid SuccessorNodeId { get; init; }

    /// <summary>Gets the type (FS, SS, FF, SF).</summary>
    public string DependencyType { get; init; } = "FS";

    /// <summary>Gets the lag in working days.</summary>
    public int LagDays { get; init; }
}
