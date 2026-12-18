// <copyright file="StartTimerCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="StartTimerCommand"/>.</summary>
public sealed class StartTimerCommandValidator : AbstractValidator<StartTimerCommand>
{
    /// <summary>Initializes a new instance of the <see cref="StartTimerCommandValidator"/> class.</summary>
    public StartTimerCommandValidator()
    {
        this.Check((command, failures) => TimeEntryRules.Timer(failures, command));
    }
}
