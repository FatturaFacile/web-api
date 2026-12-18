// <copyright file="UpdateTimeEntryCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Validates <see cref="UpdateTimeEntryCommand"/>.</summary>
public sealed class UpdateTimeEntryCommandValidator : AbstractValidator<UpdateTimeEntryCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateTimeEntryCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public UpdateTimeEntryCommandValidator(TimeProvider clock)
    {
        this.Check((command, failures) =>
            TimeEntryRules.Entry(failures, command.Fields, Presence.RequiredWhenSent, DateOnly.FromDateTime(clock.GetUtcNow().UtcDateTime)));
    }
}
