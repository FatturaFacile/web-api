// <copyright file="UpdateBankReconciliationRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Validates <see cref="UpdateBankReconciliationRuleCommand"/>: only the fields that were sent are checked.
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="accounts">The ledger account repository.</param>
public sealed class UpdateBankReconciliationRuleCommandValidator(IRepository<BankReconciliationRule> rules, IRepository<LedgerAccount> accounts)
    : BankRuleValidator<UpdateBankReconciliationRuleCommand>(creating: false, rules, accounts);
