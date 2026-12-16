// <copyright file="GetBudgetPlanQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Gets a plan with its lines.</summary>
/// <param name="Id">The plan.</param>
public sealed record GetBudgetPlanQuery(Guid Id) : IQuery<BudgetPlanDto>;
