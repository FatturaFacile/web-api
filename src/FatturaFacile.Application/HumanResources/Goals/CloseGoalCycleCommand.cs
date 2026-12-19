// <copyright file="CloseGoalCycleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Closes a goal cycle: its goals are frozen, the finished ones are marked completed and the drafts are cancelled.</summary>
/// <param name="Id">The cycle.</param>
public sealed record CloseGoalCycleCommand(Guid Id) : ICommand<GoalCycleDto>, ITransactionalRequest;
