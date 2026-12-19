// <copyright file="BoardStageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>One column of the recruiting board of a job opening.</summary>
public sealed record BoardStageDto
{
    /// <summary>Gets the stage.</summary>
    public string Stage { get; init; } = string.Empty;

    /// <summary>Gets the label of the stage in the language of the request.</summary>
    public string Label { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the company uses the stage.</summary>
    public bool Enabled { get; init; }

    /// <summary>Gets the number of applications in the stage.</summary>
    public int Count { get; init; }

    /// <summary>Gets the applications in the stage.</summary>
    public IReadOnlyList<CandidateCardDto> Applications { get; init; } = [];
}
