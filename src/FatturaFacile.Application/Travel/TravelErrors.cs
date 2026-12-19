// <copyright file="TravelErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Travel;

/// <summary>The business errors of the travel expense module.</summary>
public static class TravelErrors
{
    /// <summary>The caller may not do this in travel expense.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException Forbidden() =>
        new("travel_forbidden", "You are not allowed to do this in travel expense.");

    /// <summary>The per-diem rate does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PerDiemRateNotFound() => new("travel_per_diem_rate_not_found", "Per-diem rate not found.", parameters: null);

    /// <summary>The mileage rate does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException MileageRateNotFound() => new("travel_mileage_rate_not_found", "Mileage rate not found.", parameters: null);

    /// <summary>The trip does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TripNotFound() => new("travel_trip_not_found", "Trip not found.", parameters: null);

    /// <summary>A per-diem rate already exists for the key.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PerDiemRateExists() => new(
        "travel_per_diem_rate_exists",
        "year",
        "A per-diem rate already exists for this jurisdiction, year, scope and country.");

    /// <summary>A mileage rate already exists for the key.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException MileageRateExists() => new(
        "travel_mileage_rate_exists",
        "year",
        "A mileage rate already exists for this jurisdiction, year and vehicle type.");

    /// <summary>A trip is requested for another employee by someone who is not a manager.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException OwnTripOnly() => new(
        "travel_trip_own_only",
        "user_id",
        "You can only request trips for yourself.");

    /// <summary>The employee of a trip is not a member of the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException EmployeeNotMember() => new(
        "travel_employee_not_member",
        "user_id",
        "The selected user id is invalid.");

    /// <summary>The advance exceeds the estimated budget.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AdvanceExceedsBudget() => new(
        "travel_advance_exceeds_budget",
        "advance_amount",
        "The advance cannot exceed the estimated budget.");

    /// <summary>The leg does not exist on the trip.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException LegNotFound() => new("travel_leg_not_found", "Leg not found.", parameters: null);

    /// <summary>The mileage claim does not exist on the trip.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException MileageClaimNotFound() => new("travel_mileage_claim_not_found", "Mileage claim not found.", parameters: null);

    /// <summary>The expense is not linked to the trip.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ExpenseLinkNotFound() => new("travel_expense_link_not_found", "The expense is not linked to this trip.", parameters: null);

    /// <summary>The itinerary, mileage claims or linked expenses of a trip that is not being worked on are changed.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException TripNotEditable() => new(
        "travel_trip_not_editable",
        "status",
        "The trip can no longer be changed in its current status.");

    /// <summary>The request of a trip that is not a draft is changed.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException OnlyDraftEditable() => new(
        "travel_trip_only_draft_editable",
        "status",
        "Only a draft trip can be changed: withdraw it or reopen it first.");

    /// <summary>A trip that is not a draft is deleted.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException OnlyDraftDeletable() => new(
        "travel_trip_only_draft_deletable",
        "status",
        "Only a draft trip can be deleted.");

    /// <summary>The trip is not in a status that allows the transition.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The wanted status.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException InvalidTransition(string from, string to) => new(
        "travel_trip_invalid_transition",
        "status",
        $"A trip that is {from} cannot become {to}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to });

    /// <summary>The trip is completed before its first day.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException NotStarted() => new(
        "travel_trip_not_started",
        "status",
        "The trip has not started yet.");

    /// <summary>The advance is recorded for a trip that is neither approved nor completed.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AdvanceNotPayableNow() => new(
        "travel_advance_not_payable_now",
        "status",
        "The advance can be recorded only for an approved or completed trip.");

    /// <summary>The advance is recorded for a trip that asks for none.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AdvanceNone() => new(
        "travel_advance_none",
        "advance_amount",
        "The trip has no advance.");

    /// <summary>The advance is recorded twice.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AdvanceAlreadyPaid() => new(
        "travel_advance_already_paid",
        "paid_at",
        "The advance has already been recorded as paid.");

    /// <summary>The cost of a leg is in another currency than the trip.</summary>
    /// <param name="trip">The currency of the trip.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LegCurrencyMismatch(string trip) => new(
        "travel_leg_currency_mismatch",
        "currency",
        $"The cost of a leg must be in the currency of the trip ({trip}).",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["trip"] = trip });

    /// <summary>A hotel leg has no check-in or check-out.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LegHotelNeedsDates() => new(
        "travel_leg_hotel_needs_dates",
        "departs_at",
        "A hotel stay needs check-in and check-out.");

    /// <summary>A mileage claim is dated outside the trip.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException MileageDateOutsideTrip() => new(
        "travel_mileage_date_outside_trip",
        "travel_date",
        "The journey is outside the dates of the trip.");

    /// <summary>The company has no mileage rate for the claim.</summary>
    /// <param name="jurisdiction">The jurisdiction of the trip.</param>
    /// <param name="year">The year of the journey.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException MileageRateMissing(string jurisdiction, int year) => new(
        "travel_mileage_rate_missing",
        "vehicle_type",
        $"No mileage rate for {jurisdiction} in {year.ToString(System.Globalization.CultureInfo.InvariantCulture)} for this vehicle: add it to the rate table.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["jurisdiction"] = jurisdiction, ["year"] = year });

    /// <summary>The mileage rate is in another currency than the trip.</summary>
    /// <param name="rate">The currency of the rate.</param>
    /// <param name="trip">The currency of the trip.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException MileageCurrencyMismatch(string rate, string trip) => new(
        "travel_mileage_currency_mismatch",
        "currency",
        $"The mileage rate is in {rate} but the trip is in {trip}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["rate"] = rate, ["trip"] = trip });

    /// <summary>The expense does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ExpenseNotFound() => new(
        "travel_expense_not_found",
        "expense_id",
        "The selected expense id is invalid.");

    /// <summary>The expense belongs to another employee than the trip.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ExpenseOtherEmployee() => new(
        "travel_expense_other_employee",
        "expense_id",
        "The expense belongs to another employee.");

    /// <summary>The expense is not reimbursable.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ExpenseNotReimbursable() => new(
        "travel_expense_not_reimbursable",
        "expense_id",
        "Only a reimbursable expense can be linked to a trip.");

    /// <summary>The expense was rejected.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ExpenseRejected() => new(
        "travel_expense_rejected",
        "expense_id",
        "A rejected expense cannot be linked to a trip.");

    /// <summary>The expense is in another currency than the trip.</summary>
    /// <param name="expense">The currency of the expense.</param>
    /// <param name="trip">The currency of the trip.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ExpenseCurrencyMismatch(string expense, string trip) => new(
        "travel_expense_currency_mismatch",
        "expense_id",
        $"The expense is in {expense} but the trip is in {trip}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["expense"] = expense, ["trip"] = trip });

    /// <summary>The expense is dated outside the window around the trip.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ExpenseDateOutsideTrip() => new(
        "travel_expense_date_outside_trip",
        "expense_id",
        "The expense is dated too far from the trip.");

    /// <summary>The expense settles another trip.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ExpenseAlreadyLinked() => new(
        "travel_expense_already_linked",
        "expense_id",
        "The expense is already linked to a trip.");

    /// <summary>A trip that is not a draft is submitted.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException SubmitOnlyDraft() => new(
        "travel_trip_submit_only_draft",
        "status",
        "Only a draft trip can be submitted.");

    /// <summary>The employee already has another active trip in the dates of the trip.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException OverlapsAnother() => new(
        "travel_trip_overlaps_another",
        "start_date",
        "The employee already has a submitted, approved or completed trip in these dates.");

    /// <summary>A trip that is not completed is reconciled.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ReconcileOnlyCompleted() => new(
        "travel_trip_reconcile_only_completed",
        "status",
        "Only a completed trip can be reconciled.");

    /// <summary>Linked expenses are still waiting for approval.</summary>
    /// <param name="count">The number of expenses.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PendingExpenses(int count) => new(
        "travel_trip_pending_expenses",
        "expenses",
        $"{count.ToString(System.Globalization.CultureInfo.InvariantCulture)} linked expense(s) are still waiting for approval: approve or unlink them first.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["count"] = count });

    /// <summary>A per-diem day is outside the dates of the trip.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PerDiemDayOutsideTrip() => new(
        "travel_per_diem_day_outside_trip",
        "days",
        "A day is outside the dates of the trip.");

    /// <summary>The company has no per-diem rate for a day of the trip.</summary>
    /// <param name="jurisdiction">The jurisdiction of the trip.</param>
    /// <param name="year">The year of the day.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PerDiemRateMissing(string jurisdiction, int year) => new(
        "travel_per_diem_rate_missing",
        "rate",
        $"No per-diem rate for {jurisdiction} in {year.ToString(System.Globalization.CultureInfo.InvariantCulture)}: add it to the rate table.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["jurisdiction"] = jurisdiction, ["year"] = year });

    /// <summary>The per-diem rate is in another currency than the trip.</summary>
    /// <param name="rate">The currency of the rate.</param>
    /// <param name="trip">The currency of the trip.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PerDiemCurrencyMismatch(string rate, string trip) => new(
        "travel_per_diem_currency_mismatch",
        "currency",
        $"The per-diem rate is in {rate} but the trip is in {trip}.",
        new Dictionary<string, object?>(StringComparer.Ordinal) { ["rate"] = rate, ["trip"] = trip });
}
