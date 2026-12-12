// <copyright file="ReverseRebateAccrualRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Rebates;
using FluentValidation;

namespace FatturaFacile.Application.Rebates.Runs;

/// <summary>
/// Validates <see cref="ReverseRebateAccrualRunCommand"/> (Laravel "ReverseRunRequest"): the reason is required.
/// </summary>
public sealed class ReverseRebateAccrualRunCommandValidator : AbstractValidator<ReverseRebateAccrualRunCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ReverseRebateAccrualRunCommandValidator"/> class.
    /// </summary>
    public ReverseRebateAccrualRunCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "reason", command.Reason, Presence.Required, RebateAccrualRun.ReasonMaxLength));
    }
}
