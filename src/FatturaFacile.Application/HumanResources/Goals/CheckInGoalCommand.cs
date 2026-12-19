// <copyright file="CheckInGoalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Records the new value of a key result, or the progress of a goal that has no key results or child goals.</summary>
public sealed record CheckInGoalCommand : ICommand<GoalCheckInDto>, ITransactionalRequest
{
    /// <summary>Gets the goal.</summary>
    public Guid GoalId { get; init; }

    /// <summary>Gets the key result the check-in moves.</summary>
    public Optional<Guid?> KeyResultId { get; init; }

    /// <summary>Gets the new value of the key result.</summary>
    public Optional<decimal?> Value { get; init; }

    /// <summary>Gets the progress of a goal without key results, from 0 to 100.</summary>
    public Optional<decimal?> Progress { get; init; }

    /// <summary>Gets the comment.</summary>
    public Optional<string?> Comment { get; init; }
}
