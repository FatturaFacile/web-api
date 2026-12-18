// <copyright file="CloseTimePeriodCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Validates <see cref="CloseTimePeriodCommand"/>.</summary>
public sealed class CloseTimePeriodCommandValidator : AbstractValidator<CloseTimePeriodCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CloseTimePeriodCommandValidator"/> class.</summary>
    public CloseTimePeriodCommandValidator()
    {
        this.Check<CloseTimePeriodCommand>((command, failures) =>
        {
            TimeRulesValidation.Whole(failures, "year", command.Year, Presence.Required, TimeRulesValidation.MinimumYear, TimeRulesValidation.MaximumYear);
            TimeRulesValidation.Whole(failures, "month", command.Month, Presence.Required, 1, 12);
            _ = ContractRules.Filled(failures, "transfer_to_payroll", command.TransferToPayroll, Presence.RequiredWhenSent);
        });
    }
}
