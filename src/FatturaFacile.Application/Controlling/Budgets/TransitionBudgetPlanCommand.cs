// <copyright file="TransitionBudgetPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Moves a plan one step of its workflow: submitted, approved or locked.</summary>
/// <param name="Id">The plan.</param>
/// <param name="Target">The status to reach.</param>
public sealed record TransitionBudgetPlanCommand(Guid Id, string Target) : ICommand<BudgetPlanDto>, ITransactionalRequest;
