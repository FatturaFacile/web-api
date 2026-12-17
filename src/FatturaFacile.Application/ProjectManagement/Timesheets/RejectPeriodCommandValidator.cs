// <copyright file="RejectPeriodCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="RejectPeriodCommand"/>.</summary>
public sealed class RejectPeriodCommandValidator : AbstractValidator<RejectPeriodCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectPeriodCommandValidator"/> class.</summary>
    public RejectPeriodCommandValidator()
    {
        this.Check((command, failures) => TimesheetRules.RejectionReason(failures, command.Reason));
    }
}
