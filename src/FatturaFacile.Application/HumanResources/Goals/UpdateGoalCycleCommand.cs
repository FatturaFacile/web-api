// <copyright file="UpdateGoalCycleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Changes the name, the dates or the status (draft or active) of a cycle that is not closed.</summary>
public sealed record UpdateGoalCycleCommand : GoalCycleFields, ICommand<GoalCycleDto>, ITransactionalRequest
{
    /// <summary>Gets the cycle.</summary>
    public Guid Id { get; init; }
}
