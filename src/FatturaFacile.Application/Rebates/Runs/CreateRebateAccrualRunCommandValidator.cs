// <copyright file="CreateRebateAccrualRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Runs;

/// <summary>
/// Validates <see cref="CreateRebateAccrualRunCommand"/> (Laravel "AccrualRunRequest"): both dates are optional and the start cannot follow
/// the end.
/// </summary>
public sealed class CreateRebateAccrualRunCommandValidator : AbstractValidator<CreateRebateAccrualRunCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRebateAccrualRunCommandValidator"/> class.
    /// </summary>
    public CreateRebateAccrualRunCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "period_end", command.PeriodEnd, Presence.Optional);
            _ = ContractRules.Filled(failures, "period_start", command.PeriodStart, Presence.Optional);
            if (command.PeriodStart.Value is { } start && command.PeriodEnd.Value is { } end && start > end)
            {
                ContractRules.Add(failures, "period_start", "The period start field must be a date before or equal to period end.");
            }
        });
    }
}
