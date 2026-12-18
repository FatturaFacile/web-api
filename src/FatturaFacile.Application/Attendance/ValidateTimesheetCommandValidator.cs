// <copyright file="ValidateTimesheetCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="ValidateTimesheetCommand"/>.</summary>
public sealed class ValidateTimesheetCommandValidator : AbstractValidator<ValidateTimesheetCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ValidateTimesheetCommandValidator"/> class.</summary>
    public ValidateTimesheetCommandValidator()
    {
        this.Check<ValidateTimesheetCommand>((command, failures) => ContractRules.Text(failures, "note", command.Note, Presence.Optional, 1000));
    }
}
