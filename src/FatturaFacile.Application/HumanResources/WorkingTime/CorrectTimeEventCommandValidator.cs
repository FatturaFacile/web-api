// <copyright file="CorrectTimeEventCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Validates <see cref="CorrectTimeEventCommand"/>.</summary>
public sealed class CorrectTimeEventCommandValidator : AbstractValidator<CorrectTimeEventCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CorrectTimeEventCommandValidator"/> class.</summary>
    /// <param name="clock">The clock.</param>
    public CorrectTimeEventCommandValidator(TimeProvider clock)
    {
        this.Check<CorrectTimeEventCommand>((command, failures) =>
        {
            TimeValidation.Kind(failures, command.EventType, Presence.RequiredWhenSent, command.Source, Presence.RequiredWhenSent);
            TimeValidation.Details(failures, command.Note, command.WorkLocation, command.WorkLocationNote);
            _ = TimeValidation.Instant(failures, "occurred_at", command.OccurredAt, Presence.RequiredWhenSent, clock, refuseFuture: true);
            TimeValidation.CheckReason(failures, command.Reason, Presence.Required);
        });
    }
}
