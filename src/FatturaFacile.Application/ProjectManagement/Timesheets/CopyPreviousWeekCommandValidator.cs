// <copyright file="CopyPreviousWeekCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="CopyPreviousWeekCommand"/>.</summary>
public sealed class CopyPreviousWeekCommandValidator : AbstractValidator<CopyPreviousWeekCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CopyPreviousWeekCommandValidator"/> class.</summary>
    public CopyPreviousWeekCommandValidator()
    {
        this.Check((command, failures) => TimesheetRules.Week(failures, "week_iso", command.WeekIso.Value));
    }
}
