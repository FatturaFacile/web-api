// <copyright file="ScheduleGroupDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>A schedule group with the versions of its rules, newest first.</summary>
public sealed record ScheduleGroupDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the group is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the versions of the rules, newest first.</summary>
    public IReadOnlyList<ScheduleGroupRuleDto> Rules { get; init; } = [];
}
