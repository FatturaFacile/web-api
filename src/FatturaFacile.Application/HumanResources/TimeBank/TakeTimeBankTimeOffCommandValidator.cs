// <copyright file="TakeTimeBankTimeOffCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Validates <see cref="TakeTimeBankTimeOffCommand"/>.</summary>
public sealed class TakeTimeBankTimeOffCommandValidator : AbstractValidator<TakeTimeBankTimeOffCommand>
{
    /// <summary>Initializes a new instance of the <see cref="TakeTimeBankTimeOffCommandValidator"/> class.</summary>
    public TakeTimeBankTimeOffCommandValidator()
    {
        this.Check<TakeTimeBankTimeOffCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            _ = ContractRules.Filled(failures, "date", command.Date, Presence.Required);
            TimeRulesValidation.Whole(failures, "minutes", command.Minutes, Presence.Required, 1, TimeBankValidation.MaximumMinutes);
            ContractRules.Text(failures, "reason", command.Reason, Presence.Optional, 1000);
        });
    }
}
