// <copyright file="PflTreeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.PortfolioPlans;

/// <summary>A project with its plan.</summary>
public sealed record PflTreeDto
{
    /// <summary>Gets the project.</summary>
    public PflProjectDto? Project { get; init; }

    /// <summary>Gets the WBS nodes.</summary>
    public IReadOnlyList<PflWbsNodeDto> Nodes { get; init; } = [];

    /// <summary>Gets the links.</summary>
    public IReadOnlyList<PflDependencyDto> Dependencies { get; init; } = [];

    /// <summary>Gets the baselines, newest first.</summary>
    public IReadOnlyList<PflBaselineDto> Baselines { get; init; } = [];
}
