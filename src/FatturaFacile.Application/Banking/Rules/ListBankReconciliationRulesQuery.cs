// <copyright file="ListBankReconciliationRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Lists the bank reconciliation rules by priority ("GET /api/v1/banking/reconciliation-rules").
/// </summary>
/// <param name="Grid">The grid parameters.</param>
public sealed record ListBankReconciliationRulesQuery(GridRequest Grid) : IQuery<GridResult<BankReconciliationRuleDto>>;
