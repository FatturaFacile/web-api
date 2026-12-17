// <copyright file="GetTimesheetMatrixQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="GetTimesheetMatrixQuery"/>.</summary>
public sealed class GetTimesheetMatrixQueryValidator : AbstractValidator<GetTimesheetMatrixQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetTimesheetMatrixQueryValidator"/> class.</summary>
    public GetTimesheetMatrixQueryValidator()
    {
        this.Check((command, failures) => TimesheetRules.Week(failures, "week", command.Week));
    }
}
