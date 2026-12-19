// <copyright file="RosterErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ShiftPlanning;

/// <summary>The business errors of shift planning.</summary>
public static class RosterErrors
{
    /// <summary>The caller has no employee record.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException NoEmployee() =>
        new("roster_no_employee", "No employee record is linked to your account.");

    /// <summary>Only the assigned employee may offer a shift.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException NotYourShift() =>
        new("roster_not_your_shift", "Only the assigned employee can offer a shift for a swap.");

    /// <summary>The swap was not offered to the caller.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException SwapNotOffered() =>
        new("roster_swap_not_offered", "This swap was not offered to you.");

    /// <summary>The shift does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException AssignmentNotFound() =>
        new("roster_assignment_not_found", "Unknown shift assignment.", parameters: null);

    /// <summary>The roster period does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PeriodNotFound() =>
        new("roster_period_not_found", "Unknown roster period.", parameters: null);

    /// <summary>The template does not exist or is inactive.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TemplateNotFound() =>
        new("roster_template_not_found", "Unknown or inactive shift template.", parameters: null);

    /// <summary>The swap request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SwapNotFound() =>
        new("roster_swap_not_found", "Unknown swap request.", parameters: null);

    /// <summary>The shift of a swap no longer exists.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SwapShiftGone() =>
        new("roster_swap_shift_gone", "A shift of the swap no longer exists.", parameters: null);

    /// <summary>The shift has already been taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ShiftTaken() =>
        new("roster_shift_taken", "The shift has already been taken.");

    /// <summary>The shift is already offered in an open swap.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException SwapAlreadyOpen() =>
        new("roster_swap_already_open", "The shift is already offered in an open swap request.");

    /// <summary>The swap is not waiting for a colleague.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException SwapNotPending() =>
        new("roster_swap_not_pending", "The swap is no longer waiting for a colleague.");

    /// <summary>The roster is locked.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PeriodLocked() =>
        new("roster_period_locked", "The roster is locked and can no longer be changed.");

    /// <summary>The date is outside the period.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DateOutsidePeriod() =>
        new("roster_date_outside_period", "The shift date is outside the roster period.");

    /// <summary>Open shifts can be claimed only on a published roster.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ClaimNeedsPublished() =>
        new("roster_claim_needs_published", "Open shifts can be claimed only on a published roster.");

    /// <summary>Shifts can be swapped only on a published roster.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException SwapNeedsPublished() =>
        new("roster_swap_needs_published", "Shifts can be swapped only on a published roster.");

    /// <summary>The shift has already started.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ShiftStarted() =>
        new("roster_shift_started", "The shift has already started.");

    /// <summary>A shift cannot be swapped with oneself.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException SwapWithSelf() =>
        new("roster_swap_with_self", "A shift cannot be swapped with yourself.");

    /// <summary>The shift to receive does not belong to the chosen colleague.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException CounterShiftNotPeers() =>
        new("roster_counter_shift_not_peers", "The shift to receive must belong to the chosen colleague.");

    /// <summary>A referenced record does not exist in the company.</summary>
    /// <param name="field">The field that names it.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException UnknownReference(string field)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(field);
        return new("roster_unknown_reference", field, "The selected " + field.Replace('_', ' ') + " is invalid.");
    }

    /// <summary>Another roster already covers the dates and the location.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PeriodOverlap() =>
        new("roster_period_overlap", "A roster period already exists for these dates and this location.");

    /// <summary>The period does not span the days its type promises.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PeriodMalformed() =>
        new("roster_period_malformed", "The roster period is not well formed: a week spans seven days, a month one calendar month.");

    /// <summary>Only a draft roster can be published.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PeriodNotDraft() =>
        new("roster_period_not_draft", "Only a draft roster can be published.");

    /// <summary>Only a published roster can be locked.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PeriodNotPublished() =>
        new("roster_period_not_published", "Only a published roster can be locked.");

    /// <summary>A rotation pattern has nobody to rotate or nothing to rotate through.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PatternIncomplete() =>
        new("roster_pattern_incomplete", "A rotation pattern needs at least one employee and one active shift template.");

    /// <summary>The code of a template is already in use.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException TemplateCodeTaken() =>
        new("roster_template_code_taken", "code", "The code has already been taken.");

    /// <summary>The swap is not waiting for the manager.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException SwapNotAwaitingManager() =>
        new("roster_swap_not_awaiting_manager", "The swap is not waiting for the manager.");

    /// <summary>A shift of the swap changed hands after the request.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException SwapChangedHands() =>
        new("roster_swap_changed_hands", "A shift of the swap changed hands after the request.");

    /// <summary>The window of a query ends before it starts.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException WindowReversed() =>
        new("roster_window_reversed", "to", "The to field must be a date after or equal to from.");
}
