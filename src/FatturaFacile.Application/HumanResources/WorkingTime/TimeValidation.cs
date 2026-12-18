// <copyright file="TimeValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>The field rules shared by the working time forms, worded like the Laravel form requests.</summary>
public static class TimeValidation
{
    private const int FutureToleranceMinutes = 5;

    /// <summary>Checks the kind and the source of a clock event.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="eventType">The kind.</param>
    /// <param name="eventTypePresence">Whether the kind must be sent.</param>
    /// <param name="source">The source.</param>
    /// <param name="sourcePresence">Whether the source must be sent.</param>
    public static void Kind(ICollection<ValidationFailure> failures, Optional<string?> eventType, Presence eventTypePresence, Optional<string?> source, Presence sourcePresence)
    {
        ContractRules.OneOf(failures, "event_type", eventType, eventTypePresence, ClockEventTypes.All);
        ContractRules.OneOf(failures, "source", source, sourcePresence, ClockSources.All);
    }

    /// <summary>Checks the note and the work location of a clock event.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="note">The note.</param>
    /// <param name="location">The work location.</param>
    /// <param name="locationNote">The note on the work location.</param>
    public static void Details(ICollection<ValidationFailure> failures, Optional<string?> note, Optional<string?> location, Optional<string?> locationNote)
    {
        ContractRules.Text(failures, "note", note, Presence.Optional, 1000);
        ContractRules.OneOf(failures, "work_location", location, Presence.Optional, WorkLocations.All);
        ContractRules.Text(failures, "work_location_note", locationNote, Presence.Optional, 255);
    }

    /// <summary>Checks a reason: at least three and at most 1000 characters.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="text">The reason.</param>
    /// <param name="presence">Whether the reason must be sent.</param>
    public static void CheckReason(ICollection<ValidationFailure> failures, Optional<string?> text, Presence presence)
    {
        ContractRules.Text(failures, "reason", text, presence, 1000);
        if (text.Or(fallback: null) is { Length: > 0 and < 3 })
        {
            ContractRules.Add(failures, "reason", "The reason field must be at least 3 characters.");
        }
    }

    /// <summary>Checks a date and time, written in local time or with an offset.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the field must be sent.</param>
    /// <param name="clock">The clock, to refuse the future when <paramref name="refuseFuture"/> is set.</param>
    /// <param name="refuseFuture">Whether an instant after now (five minutes of tolerance) is refused.</param>
    /// <returns>The instant in UTC, or null when it is missing or invalid.</returns>
    public static DateTime? Instant(ICollection<ValidationFailure> failures, string field, Optional<string?> value, Presence presence, TimeProvider clock, bool refuseFuture)
    {
        ArgumentNullException.ThrowIfNull(clock);
        var text = value.Or(fallback: null);
        if (text is null)
        {
            if (presence == Presence.Required || (presence == Presence.RequiredWhenSent && value.HasValue))
            {
                ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field is required.");
            }

            return null;
        }

        if (!TimeClock.TryParse(text, out var utc))
        {
            ContractRules.Add(failures, field, $"The {ContractRules.Label(field)} field must be a valid date.");
            return null;
        }

        if (refuseFuture && utc > clock.GetUtcNow().UtcDateTime.AddMinutes(FutureToleranceMinutes))
        {
            ContractRules.Add(failures, field, "Future clock events cannot be recorded.");
            return null;
        }

        return utc;
    }
}
