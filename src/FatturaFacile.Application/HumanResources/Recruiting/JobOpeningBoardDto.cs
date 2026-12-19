// <copyright file="JobOpeningBoardDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>A job opening with its applications grouped by pipeline stage.</summary>
public sealed record JobOpeningBoardDto
{
    /// <summary>Gets the opening.</summary>
    public JobOpeningDto JobOpening { get; init; } = new();

    /// <summary>Gets the seven stages in pipeline order.</summary>
    public IReadOnlyList<BoardStageDto> Stages { get; init; } = [];
}
