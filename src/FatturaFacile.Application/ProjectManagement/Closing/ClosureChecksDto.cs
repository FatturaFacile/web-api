// <copyright file="ClosureChecksDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Closing;

/// <summary>What prevents the closure of a project and what deserves attention.</summary>
public sealed record ClosureChecksDto
{
    /// <summary>Gets a value indicating whether nothing prevents the closure.</summary>
    public bool CanClose { get; init; }

    /// <summary>Gets what prevents the closure.</summary>
    public IReadOnlyList<ClosureIssueDto> Blockers { get; init; } = [];

    /// <summary>Gets what deserves attention.</summary>
    public IReadOnlyList<ClosureIssueDto> Warnings { get; init; } = [];
}
