// <copyright file="PipelineStageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>A stage of the hiring pipeline.</summary>
public sealed record PipelineStageDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the position in the pipeline.</summary>
    public int SortOrder { get; init; }

    /// <summary>Gets the outcome the stage closes an application with (hired or rejected), or null.</summary>
    public string? Outcome { get; init; }
}
