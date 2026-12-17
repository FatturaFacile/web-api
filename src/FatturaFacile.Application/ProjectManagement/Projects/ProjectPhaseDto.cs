// <copyright file="ProjectPhaseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Projects;

/// <summary>A phase of a project.</summary>
public sealed record ProjectPhaseDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the position.</summary>
    public int SequenceOrder { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the planned start.</summary>
    public DateOnly PlannedStartDate { get; init; }

    /// <summary>Gets the planned end.</summary>
    public DateOnly PlannedEndDate { get; init; }
}
