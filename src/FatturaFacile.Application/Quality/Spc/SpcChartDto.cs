// <copyright file="SpcChartDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Spc;

/// <summary>The X-bar/R control chart of a characteristic.</summary>
public sealed record SpcChartDto
{
    /// <summary>Gets the characteristic.</summary>
    public Guid CharacteristicId { get; init; }

    /// <summary>Gets the subgroup size.</summary>
    public int SubgroupSize { get; init; }

    /// <summary>Gets the number of subgroups.</summary>
    public int SubgroupCount { get; init; }

    /// <summary>Gets a value indicating whether there are enough subgroups.</summary>
    public bool IsReliable { get; init; }

    /// <summary>Gets the points, oldest first.</summary>
    public IReadOnlyList<SpcPointDto> Points { get; init; } = [];

    /// <summary>Gets the limits, from two subgroups.</summary>
    public SpcLimitsDto? Limits { get; init; }

    /// <summary>Gets the capability, from two subgroups.</summary>
    public SpcCapabilityDto? Capability { get; init; }

    /// <summary>Gets the rules triggered.</summary>
    public IReadOnlyList<SpcViolationDto> Violations { get; init; } = [];

    /// <summary>Gets a value indicating whether no rule is triggered.</summary>
    public bool InControl { get; init; }
}
