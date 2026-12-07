// <copyright file="CreateBankReconciliationRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Creates a bank reconciliation rule ("POST /api/v1/banking/reconciliation-rules").
/// </summary>
public sealed record CreateBankReconciliationRuleCommand : BankRuleFields, ICommand<BankReconciliationRuleDto>, ITransactionalRequest;
