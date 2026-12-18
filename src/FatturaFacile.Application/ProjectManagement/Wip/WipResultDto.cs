// <copyright file="WipResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Wip;

/// <summary>The runs of a valuation request and the projects it skipped.</summary>
public sealed record WipResultDto
{
    /// <summary>Gets the runs.</summary>
    public IReadOnlyList<WipRunOutcomeDto> Runs { get; init; } = [];

    /// <summary>Gets the projects that could not be valued.</summary>
    public IReadOnlyList<WipSkippedDto> Skipped { get; init; } = [];
}
