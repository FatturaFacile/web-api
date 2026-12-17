// <copyright file="GetUnbilledHoursQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="GetUnbilledHoursQuery"/>.</summary>
public sealed class GetUnbilledHoursQueryValidator : AbstractValidator<GetUnbilledHoursQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetUnbilledHoursQueryValidator"/> class.</summary>
    public GetUnbilledHoursQueryValidator()
    {
        this.Check((command, failures) => TimesheetRules.OptionalDate(failures, "up_to", command.UpTo));
    }
}
