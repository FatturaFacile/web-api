// <copyright file="ScheduleGroupMemberDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The membership of a user in a schedule group.</summary>
public sealed record ScheduleGroupMemberDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the group.</summary>
    public Guid ScheduleGroupId { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the first day of the membership.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the last day of the membership.</summary>
    public DateOnly? ValidTo { get; init; }
}
