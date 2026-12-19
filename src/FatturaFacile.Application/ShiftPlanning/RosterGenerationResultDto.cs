// <copyright file="RosterGenerationResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>A generated draft roster and what was put in it.</summary>
public sealed record RosterGenerationResultDto
{
    /// <summary>Gets the draft period.</summary>
    public RosterPeriodDto Period { get; init; } = new();

    /// <summary>Gets the number of shifts created.</summary>
    public int Created { get; init; }

    /// <summary>Gets the number of open shifts among them.</summary>
    public int Open { get; init; }

    /// <summary>Gets the number of shifts with a blocking finding.</summary>
    public int Blocking { get; init; }

    /// <summary>Gets the number of warnings.</summary>
    public int Warnings { get; init; }
}
