// <copyright file="SpcViolationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>An out of control rule triggered by a point.</summary>
public sealed record SpcViolationDto
{
    /// <summary>Gets the sample that completes the pattern.</summary>
    public Guid SampleId { get; init; }

    /// <summary>Gets the position of the point.</summary>
    public int Index { get; init; }

    /// <summary>Gets the chart: xbar or range.</summary>
    public string Chart { get; init; } = string.Empty;

    /// <summary>Gets the Nelson rule, 1 to 6.</summary>
    public int Rule { get; init; }
}
