// <copyright file="RecordTimeEventCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Validates <see cref="RecordTimeEventCommand"/>.</summary>
public sealed class RecordTimeEventCommandValidator : AbstractValidator<RecordTimeEventCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordTimeEventCommandValidator"/> class.</summary>
    /// <param name="currentUser">The current user.</param>
    /// <param name="clock">The clock.</param>
    public RecordTimeEventCommandValidator(ICurrentUserService currentUser, TimeProvider clock)
    {
        this.Check<RecordTimeEventCommand>((command, failures) =>
        {
            TimeValidation.Kind(failures, command.EventType, Presence.Required, command.Source, Presence.Optional);
            TimeValidation.Details(failures, command.Note, command.WorkLocation, command.WorkLocationNote);
            _ = TimeValidation.Instant(failures, "occurred_at", command.OccurredAt, Presence.Optional, clock, refuseFuture: true);

            // A reason is needed for an entry in the past and for the records of somebody else.
            var other = command.EmployeeId.Or(fallback: null) is { } employee && employee != currentUser.UserId;
            var reasonNeeded = command.OccurredAt.Or(fallback: null) is not null || other;
            TimeValidation.CheckReason(failures, command.Reason, reasonNeeded ? Presence.Required : Presence.Optional);
        });
    }
}
