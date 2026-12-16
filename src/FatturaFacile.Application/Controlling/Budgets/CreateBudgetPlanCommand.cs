// <copyright file="CreateBudgetPlanCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Budgets;

/// <summary>Creates an empty draft plan.</summary>
public sealed record CreateBudgetPlanCommand : BudgetPlanFields, ICommand<BudgetPlanDto>, ITransactionalRequest;
