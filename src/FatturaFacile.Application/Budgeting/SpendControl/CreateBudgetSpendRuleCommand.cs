// <copyright file="CreateBudgetSpendRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Creates a spend rule.</summary>
public sealed record CreateBudgetSpendRuleCommand : BudgetSpendRuleFields, ICommand<BudgetSpendRuleDto>, ITransactionalRequest;
