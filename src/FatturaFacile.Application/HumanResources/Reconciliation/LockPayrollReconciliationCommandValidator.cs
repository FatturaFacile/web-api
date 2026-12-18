// <copyright file="LockPayrollReconciliationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>Validates <see cref="LockPayrollReconciliationCommand"/>.</summary>
public sealed class LockPayrollReconciliationCommandValidator : AbstractValidator<LockPayrollReconciliationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LockPayrollReconciliationCommandValidator"/> class.</summary>
    public LockPayrollReconciliationCommandValidator()
    {
        this.Check<LockPayrollReconciliationCommand>((command, failures) =>
        {
            TimeRulesValidation.Period(failures, command.Year, command.Month);
            _ = ContractRules.Filled(failures, "acknowledge_blocking_anomalies", command.AcknowledgeBlockingAnomalies, Presence.RequiredWhenSent);
            ContractRules.Text(failures, "override_reason", command.OverrideReason, Presence.Optional, 1000);
            _ = ContractRules.Filled(failures, "transfer_to_payroll", command.TransferToPayroll, Presence.RequiredWhenSent);
        });
    }
}
