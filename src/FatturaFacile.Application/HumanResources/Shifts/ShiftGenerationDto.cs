// <copyright file="ShiftGenerationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>The result of a generation.</summary>
public sealed record ShiftGenerationDto
{
    /// <summary>Gets the shifts created.</summary>
    public int Created { get; init; }
}
