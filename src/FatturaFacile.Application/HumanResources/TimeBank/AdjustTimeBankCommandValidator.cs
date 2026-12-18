// <copyright file="AdjustTimeBankCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Validates <see cref="AdjustTimeBankCommand"/>.</summary>
public sealed class AdjustTimeBankCommandValidator : AbstractValidator<AdjustTimeBankCommand>
{
    /// <summary>Initializes a new instance of the <see cref="AdjustTimeBankCommandValidator"/> class.</summary>
    public AdjustTimeBankCommandValidator()
    {
        this.Check<AdjustTimeBankCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            TimeBankValidation.SignedMinutes(failures, command.Minutes, allowZero: false);
            _ = ContractRules.Filled(failures, "date", command.Date, Presence.RequiredWhenSent);
            TimeRulesValidation.Reason(failures, command.Reason);
        });
    }
}
