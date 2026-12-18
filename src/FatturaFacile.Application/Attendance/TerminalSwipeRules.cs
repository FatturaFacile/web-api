// <copyright file="TerminalSwipeRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Attendance;
using FluentValidation.Results;

namespace FatturaFacile.Application.Attendance;

/// <summary>Validation of a swipe, shared by the batch of a terminal and the single swipe of a kiosk.</summary>
public static class TerminalSwipeRules
{
    private const int MaximumIdentifier = 80;
    private const int MaximumBadge = 120;

    /// <summary>Checks a swipe.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="prefix">The path of the swipe in the request ("events.3."), empty for a single swipe.</param>
    /// <param name="swipe">The swipe.</param>
    /// <param name="allowInstant">Whether the device may send the instant of the swipe.</param>
    public static void Check(ICollection<ValidationFailure> failures, string prefix, AttTerminalSwipe swipe, bool allowInstant)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(swipe);
        ContractRules.Text(failures, prefix + "external_id", swipe.ExternalId, Presence.Optional, MaximumIdentifier);
        ContractRules.Text(failures, prefix + "badge_identifier", swipe.BadgeIdentifier, Presence.Required, MaximumBadge);
        ContractRules.OneOf(failures, prefix + "event_type", swipe.EventType, Presence.Optional, AttPunchKinds.All);
        ContractRules.OneOf(failures, prefix + "work_mode", swipe.WorkMode, Presence.Optional, AttWorkModes.All);
        if (allowInstant)
        {
            AttCorrectionRules.CheckInstant(failures, prefix + "occurred_at", swipe.OccurredAt, required: false);
        }
    }
}
