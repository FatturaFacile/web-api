// <copyright file="InspectionPlanDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>The plan of an inspection.</summary>
public sealed record InspectionPlanDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the instructions.</summary>
    public string? Instructions { get; init; }

    /// <summary>Gets the sampling method.</summary>
    public string SamplingMethod { get; init; } = string.Empty;
}
