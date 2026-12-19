// <copyright file="AddGoalKeyResultCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Adds a measurable key result to a goal; the goal progress is recomputed.</summary>
public sealed record AddGoalKeyResultCommand : GoalKeyResultFields, ICommand<GoalKeyResultDto>, ITransactionalRequest
{
    /// <summary>Gets the goal.</summary>
    public Guid GoalId { get; init; }
}
