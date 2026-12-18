// <copyright file="IngestTerminalEventsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validates <see cref="IngestTerminalEventsCommand"/>.</summary>
public sealed class IngestTerminalEventsCommandValidator : AbstractValidator<IngestTerminalEventsCommand>
{
    /// <summary>The most swipes a batch carries.</summary>
    public const int MaximumEvents = 500;

    /// <summary>Initializes a new instance of the <see cref="IngestTerminalEventsCommandValidator"/> class.</summary>
    public IngestTerminalEventsCommandValidator()
    {
        this.Check<IngestTerminalEventsCommand>((command, failures) =>
        {
            if (command.Events.Count == 0)
            {
                ContractRules.Add(failures, "events", "The events field is required.");
            }

            if (command.Events.Count > MaximumEvents)
            {
                ContractRules.Add(failures, "events", "The events field must not have more than 500 items.");
            }

            foreach (var swipe in command.Events)
            {
                TerminalSwipeRules.Check(failures, string.Create(CultureInfo.InvariantCulture, $"events.{swipe.Index}."), swipe, allowInstant: true);
            }
        });
    }
}
