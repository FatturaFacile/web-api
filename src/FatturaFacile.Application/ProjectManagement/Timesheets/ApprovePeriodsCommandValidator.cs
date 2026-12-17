// <copyright file="ApprovePeriodsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="ApprovePeriodsCommand"/>.</summary>
public sealed class ApprovePeriodsCommandValidator : AbstractValidator<ApprovePeriodsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApprovePeriodsCommandValidator"/> class.</summary>
    public ApprovePeriodsCommandValidator()
    {
        this.Check((command, failures) => TimesheetRules.Selection(failures, "period_ids", command.PeriodIds, 200));
    }
}
