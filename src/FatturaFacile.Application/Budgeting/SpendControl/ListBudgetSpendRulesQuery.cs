// <copyright file="ListBudgetSpendRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.SpendControl;

/// <summary>Lists the spend rules, the highest priority first.</summary>
/// <param name="Grid">The paging.</param>
public sealed record ListBudgetSpendRulesQuery(GridRequest Grid) : IQuery<GridResult<BudgetSpendRuleDto>>;
