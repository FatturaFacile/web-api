// <copyright file="OwnershipTreeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The ownership tree and its problems.</summary>
public sealed record OwnershipTreeDto
{
    /// <summary>Gets the top entities.</summary>
    public IReadOnlyList<NodeDto> Roots { get; init; } = [];

    /// <summary>Gets the problems.</summary>
    public IReadOnlyList<TreeIssueDto> Issues { get; init; } = [];
}
