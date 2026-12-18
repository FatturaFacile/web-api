// <copyright file="LogTimeCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="LogTimeCommand"/>.</summary>
public sealed class LogTimeCommandValidator : AbstractValidator<LogTimeCommand>
{
    /// <summary>Initializes a new instance of the <see cref="LogTimeCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public LogTimeCommandValidator(TimeProvider clock)
    {
        this.Check((command, failures) =>
            TimeEntryRules.Entry(failures, command.Fields, Presence.Required, DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime)));
    }
}
