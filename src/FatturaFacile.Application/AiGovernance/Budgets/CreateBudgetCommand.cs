// <copyright file="CreateBudgetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AiGovernance.Budgets;

/// <summary>
/// Creates a monthly token and cost budget (Laravel "BudgetController@store").
/// </summary>
public sealed record CreateBudgetCommand : BudgetFields, ICommand<BudgetDto>, ITransactionalRequest;
