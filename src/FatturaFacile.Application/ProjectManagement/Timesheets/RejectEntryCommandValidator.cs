// <copyright file="RejectEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="RejectEntryCommand"/>.</summary>
public sealed class RejectEntryCommandValidator : AbstractValidator<RejectEntryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RejectEntryCommandValidator"/> class.</summary>
    public RejectEntryCommandValidator()
    {
        this.Check((command, failures) => TimesheetRules.RejectionReason(failures, command.Reason));
    }
}
