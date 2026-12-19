// <copyright file="GoalCheckInDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>A check-in on a goal.</summary>
public sealed record GoalCheckInDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the goal.</summary>
    public Guid GoalId { get; init; }

    /// <summary>Gets the key result the check-in moved.</summary>
    public Guid? KeyResultId { get; init; }

    /// <summary>Gets the new value of the key result.</summary>
    public decimal? Value { get; init; }

    /// <summary>Gets the progress of the goal after the check-in.</summary>
    public decimal Progress { get; init; }

    /// <summary>Gets the comment.</summary>
    public string? Comment { get; init; }

    /// <summary>Gets the user who checked in.</summary>
    public Guid? CheckedInBy { get; init; }

    /// <summary>Gets the instant of the check-in.</summary>
    public DateTime CheckedInAt { get; init; }
}
