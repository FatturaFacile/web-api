// <copyright file="LeaseErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.LeaseAccounting.Common;

/// <summary>The business errors of the lease accounting module (Laravel "lease_errors").</summary>
public static class LeaseErrors
{
    private const string StatusField = "status";

    /// <summary>The lease does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException ContractNotFound() =>
        new("lease_not_found", "The lease was not found.", parameters: null);

    /// <summary>The schedule version does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException VersionNotFound() =>
        new("lease_version_not_found", "The schedule version was not found.", parameters: null);

    /// <summary>The lease cannot move to a status.</summary>
    /// <param name="status">The current status.</param>
    /// <param name="target">The requested status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException Transition(string status, string target) =>
        new("lease_transition", StatusField, $"The lease is {status}: it cannot become {target}.", Values(("status", status), ("target", target)));

    /// <summary>Only a draft can be changed.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OnlyDraftEditable(string status) =>
        new("lease_only_draft_editable", StatusField, $"The lease is {status}: only a draft can be changed. Use a remeasurement to change an active lease.", Values(("status", status)));

    /// <summary>Only a draft can be deleted.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException OnlyDraftDeletable(string status) =>
        new("lease_only_draft_deletable", StatusField, $"The lease is {status}: only a draft can be deleted.", Values(("status", status)));

    /// <summary>The operation needs an active lease.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NotActive(string status) =>
        new("lease_not_active", StatusField, $"The lease is {status}: it must be active.", Values(("status", status)));

    /// <summary>An exempt lease has no measurement.</summary>
    /// <param name="field">The field the error is reported on.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ExemptNotMeasured(string field) =>
        new("lease_exempt_not_measured", field, "A short-term or low-value lease with the exemption is expensed: it has no measurement and no schedule.");

    /// <summary>The right-of-use asset would not be positive.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NegativeRightOfUse() =>
        new("lease_negative_rou", "incentives_received", "The right-of-use asset would not be positive: the incentives received exceed the lease liability.");

    /// <summary>The term is longer than the module measures.</summary>
    /// <param name="field">The field the error is reported on.</param>
    /// <param name="max">The longest term.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TermTooLong(string field, int max) =>
        new("lease_term_too_long", field, $"The term cannot exceed {Number(max)} months.", Values(("max", max)));

    /// <summary>The term is not a whole number of payment periods.</summary>
    /// <param name="term">The term in months.</param>
    /// <param name="frequency">The months of a payment period.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TermMultiple(int term, int frequency) =>
        new("lease_term_multiple", "term_months", $"The term of {Number(term)} months must be a whole number of payment periods of {Number(frequency)} months.", Values(("term", term), ("frequency", frequency)));

    /// <summary>A certain extension needs its months.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ExtensionRequired() =>
        new("lease_extension_required", "extension_months", "State the months of the extension when it is reasonably certain to be exercised.");

    /// <summary>A certain purchase option needs price and useful life.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PurchaseOptionRequired() =>
        new("lease_purchase_option_required", "purchase_option_price", "A purchase option reasonably certain to be exercised needs its price and the useful life of the asset.");

    /// <summary>The useful life is shorter than the term.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException UsefulLifeShort() =>
        new("lease_useful_life_short", "useful_life_months", "The useful life of the asset cannot be shorter than the lease term.");

    /// <summary>The short-term exemption does not apply.</summary>
    /// <param name="max">The longest short term.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ShortTermLimit(int max) =>
        new("lease_short_term_limit", "exemption", $"A short-term lease cannot last more than {Number(max)} months nor include a purchase option that is reasonably certain to be exercised.", Values(("max", max)));

    /// <summary>The low-value exemption needs the value of the asset.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LowValueRequired() =>
        new("lease_low_value_required", "underlying_asset_value", "State the value of the asset when new to elect the low-value exemption.");

    /// <summary>The asset is worth more than the low-value threshold.</summary>
    /// <param name="value">The value of the asset.</param>
    /// <param name="max">The threshold.</param>
    /// <param name="currency">The currency.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException LowValueLimit(string value, string max, string currency) =>
        new("lease_low_value_limit", "exemption", $"The asset is worth {value} {currency} when new: the low-value exemption allows up to {max} {currency}.", Values(("value", value), ("max", max), ("currency", currency)));

    /// <summary>The effective date does not start a month of the schedule.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException EffectiveNotPeriodStart() =>
        new("lease_effective_not_period_start", "effective_date", "The effective date must be the first day of a month of the schedule.");

    /// <summary>The effective date falls in a posted period.</summary>
    /// <param name="period">The last posted period.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PeriodAlreadyPosted(int period) =>
        new("lease_period_already_posted", "effective_date", $"Periods up to {Number(period)} are already posted: the remeasurement must take effect from period {Number(period + 1)} on.", Values(("period", period), ("next", period + 1)));

    /// <summary>An index change keeps the discount rate.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RateNotAllowed() =>
        new("lease_rate_not_allowed", "new_discount_rate_percent", "An index change keeps the original discount rate.");

    /// <summary>An index change keeps the term.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TermFixedForIndex() =>
        new("lease_term_fixed_for_index", "remaining_term_months", "An index change does not change the remaining term.");

    /// <summary>The new end is not after whole payment periods.</summary>
    /// <param name="frequency">The months of a payment period.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException RemainingTermMultiple(int frequency) =>
        new("lease_remeasure_term_multiple", "remaining_term_months", $"The lease must end after a whole number of payment periods of {Number(frequency)} months.", Values(("frequency", frequency)));

    /// <summary>Only an active lease with a schedule can be posted.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException NotPostable(string status) =>
        new("lease_not_postable", StatusField, $"The lease is {status}: only an active lease with a schedule can be posted.", Values(("status", status)));

    private static string Number(int value) => value.ToString(CultureInfo.InvariantCulture);

    private static Dictionary<string, object?> Values(params (string Name, object Value)[] entries) =>
        entries.ToDictionary(v => v.Name, v => (object?)v.Value, StringComparer.Ordinal);
}
