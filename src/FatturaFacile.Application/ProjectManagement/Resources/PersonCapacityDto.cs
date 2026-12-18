// <copyright file="PersonCapacityDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProjectManagement.Resources;

/// <summary>The weekly load of a person against their capacity.</summary>
public sealed record PersonCapacityDto
{
    /// <summary>Gets the person.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the name of the person.</summary>
    public string? UserName { get; init; }

    /// <summary>Gets where the capacity comes from: resource_profile or default.</summary>
    public string CapacitySource { get; init; } = string.Empty;

    /// <summary>Gets the weeks.</summary>
    public IReadOnlyList<CapacityWeekDto> Weeks { get; init; } = [];

    /// <summary>Gets how many weeks are over-allocated.</summary>
    public int OverAllocatedWeeks { get; init; }
}
