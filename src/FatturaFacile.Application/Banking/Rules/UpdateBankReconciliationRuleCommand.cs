// <copyright file="UpdateBankReconciliationRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Banking.Rules;

/// <summary>
/// Changes a bank reconciliation rule ("PUT /api/v1/banking/reconciliation-rules/{ruleId}"): only the fields that were sent change.
/// </summary>
/// <param name="Id">The rule identifier.</param>
public sealed record UpdateBankReconciliationRuleCommand(Guid Id) : BankRuleFields, ICommand<BankReconciliationRuleDto>, ITransactionalRequest
{
    /// <inheritdoc/>
    public override Guid? RuleId => Id;
}
