// <copyright file="ExecuteRebateSettlementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Proposals;

/// <summary>
/// Validates <see cref="ExecuteRebateSettlementCommand"/>: the version, the date and the two accounts, when sent.
/// </summary>
public sealed class ExecuteRebateSettlementCommandValidator : AbstractValidator<ExecuteRebateSettlementCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ExecuteRebateSettlementCommandValidator"/> class.
    /// </summary>
    public ExecuteRebateSettlementCommandValidator()
    {
        this.Check((command, failures) =>
        {
            RebateSettlementStepValidatorRules.Check(failures, command);
            _ = ContractRules.Filled(failures, "executed_on", command.ExecutedOn, Presence.Optional);
            _ = ContractRules.Filled(failures, "payables_account_id", command.PayablesAccountId, Presence.Optional);
            _ = ContractRules.Filled(failures, "vat_account_id", command.VatAccountId, Presence.Optional);
        });
    }
}
