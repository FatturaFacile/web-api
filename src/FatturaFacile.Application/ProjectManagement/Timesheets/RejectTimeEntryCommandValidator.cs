// <copyright file="RejectTimeEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="RejectTimeEntryCommand"/>.</summary>
public sealed class RejectTimeEntryCommandValidator : AbstractValidator<RejectTimeEntryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectTimeEntryCommandValidator"/> class.</summary>
    public RejectTimeEntryCommandValidator()
    {
        this.Check((command, failures) => TimesheetRules.RejectionReason(failures, command.Reason));
    }
}
