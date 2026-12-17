// <copyright file="SubmitWeekCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="SubmitWeekCommand"/>.</summary>
public sealed class SubmitWeekCommandValidator : AbstractValidator<SubmitWeekCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SubmitWeekCommandValidator"/> class.</summary>
    public SubmitWeekCommandValidator()
    {
        this.Check((command, failures) => TimesheetRules.Submit(failures, command));
    }
}
