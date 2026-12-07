// <copyright file="CreateBankReconciliationRuleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Validates <see cref="CreateBankReconciliationRuleCommand"/>: the name and the category are required.
/// </summary>
/// <param name="rules">The rule repository.</param>
/// <param name="accounts">The ledger account repository.</param>
public sealed class CreateBankReconciliationRuleCommandValidator(IRepository<BankReconciliationRule> rules, IRepository<LedgerAccount> accounts)
    : BankRuleValidator<CreateBankReconciliationRuleCommand>(creating: true, rules, accounts);
