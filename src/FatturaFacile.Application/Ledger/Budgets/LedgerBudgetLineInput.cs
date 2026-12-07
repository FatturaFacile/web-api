// <copyright file="LedgerBudgetLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Budgets;

/// <summary>
/// A budget line as it is sent to replace the lines of a budget; the fields are checked by the validator.
/// </summary>
/// <param name="AccountId">The account.</param>
/// <param name="CostCenterId">The cost center, if any.</param>
/// <param name="PeriodNumber">The period, from 1 to 12.</param>
/// <param name="Amount">The planned amount.</param>
public sealed record LedgerBudgetLineInput(Guid? AccountId, Guid? CostCenterId, int? PeriodNumber, decimal? Amount);
