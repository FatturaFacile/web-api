// <copyright file="CreateGoalCycleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Goals;

/// <summary>Creates a goal cycle in draft or active.</summary>
public sealed record CreateGoalCycleCommand : GoalCycleFields, ICommand<GoalCycleDto>, ITransactionalRequest;
