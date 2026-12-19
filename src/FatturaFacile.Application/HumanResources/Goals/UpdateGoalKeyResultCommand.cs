// <copyright file="UpdateGoalKeyResultCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Changes a key result; the goal progress is recomputed.</summary>
public sealed record UpdateGoalKeyResultCommand : GoalKeyResultFields, ICommand<GoalKeyResultDto>, ITransactionalRequest
{
    /// <summary>Gets the key result.</summary>
    public Guid Id { get; init; }
}
