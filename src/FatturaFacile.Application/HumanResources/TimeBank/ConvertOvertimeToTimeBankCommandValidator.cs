// <copyright file="ConvertOvertimeToTimeBankCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.TimeBank;

/// <summary>Validates <see cref="ConvertOvertimeToTimeBankCommand"/>.</summary>
public sealed class ConvertOvertimeToTimeBankCommandValidator : AbstractValidator<ConvertOvertimeToTimeBankCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ConvertOvertimeToTimeBankCommandValidator"/> class.</summary>
    public ConvertOvertimeToTimeBankCommandValidator()
    {
        this.Check<ConvertOvertimeToTimeBankCommand>((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "employee_id", command.EmployeeId, Presence.Required);
            TimeBankValidation.MonthText(failures, command.Month);
        });
    }
}
