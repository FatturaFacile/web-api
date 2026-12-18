// <copyright file="OpenTimeBankCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Validates <see cref="OpenTimeBankCommand"/>.</summary>
public sealed class OpenTimeBankCommandValidator : AbstractValidator<OpenTimeBankCommand>
{
    /// <summary>Initializes a new instance of the <see cref="OpenTimeBankCommandValidator"/> class.</summary>
    public OpenTimeBankCommandValidator()
    {
        this.Check<OpenTimeBankCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            TimeBankValidation.SignedMinutes(failures, command.Minutes, allowZero: true);
            _ = ContractRules.Filled(failures, "as_of", command.AsOf, Presence.Required);
            TimeRulesValidation.Reason(failures, command.Reason);
        });
    }
}
