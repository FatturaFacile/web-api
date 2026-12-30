// <copyright file="MultiBranchErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>The business errors of the multi-branch module; the codes are those of the "BRANCH.ERR" keys of the frontend.</summary>
public static class MultiBranchErrors
{
    /// <summary>The branch does not exist or the user cannot work on it.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException BranchNotFound() =>
        new("branch_not_found", "Branch not found.", parameters: null);

    /// <summary>The branch has issued documents.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException BranchHasDocuments() =>
        new("branch_has_documents", "The branch has already issued documents and cannot be deleted: deactivate it.");

    /// <summary>The separate activity does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ActivityNotFound() =>
        new("art36_activity_not_found", "Separate activity not found.", parameters: null);

    /// <summary>The separate activity is used.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ActivityInUse() =>
        new("art36_activity_in_use", "The separate activity is in use and cannot be deleted.");

    /// <summary>Separate activities exist in Italy only.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException Art36NotApplicable() =>
        new("art36_not_applicable_ch", "Separate activities under Art. 36 DPR 633/72 apply to Italian companies only.");

    /// <summary>More than one default branch was given.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException DefaultBranchAmbiguous() =>
        new("default_branch_ambiguous", "Only one branch can be the default branch of the user.");

    /// <summary>The user is not a member of the tenant.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException UserNotFound() =>
        new("user_not_found", "The selected user id is invalid.", parameters: null);

    /// <summary>The sequence does not exist or the user cannot work on its branch.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SequenceNotFound() =>
        new("sequence_not_found", "Sequence not found.", parameters: null);

    /// <summary>The sequence has issued numbers.</summary>
    /// <param name="field">The field that cannot be changed.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException SequenceInUse(string field) =>
        new("sequence_in_use", "The sequence has already issued numbers.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["field"] = field });

    /// <summary>Another operation moved the counter.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException SequenceConflict() =>
        new("sequence_conflict", "The numbering was changed by another operation: try again.");

    /// <summary>The branch already has that pattern.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException SequenceDuplicate() =>
        new("sequence_duplicate", "prefix_pattern", "A sequence with the same pattern already exists for this branch, document type and year.");

    /// <summary>The pattern has unknown placeholders.</summary>
    /// <param name="tokens">The unknown placeholders.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PatternTokenUnknown(string tokens) =>
        new("pattern_token_unknown", "prefix_pattern", "Unsupported placeholders in the pattern.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["tokens"] = tokens });

    /// <summary>The pattern needs an activity.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PatternActivityMissing() =>
        new("pattern_activity_missing", "prefix_pattern", "The pattern uses the activity code but the sequence has no separate activity.");

    /// <summary>The date is outside the fiscal year.</summary>
    /// <param name="date">The date.</param>
    /// <param name="year">The fiscal year.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException DocumentDateOutsideFiscalYear(DateOnly date, int year) =>
        new("document_date_outside_fiscal_year", "document_date", "The date is not in the fiscal year of the sequence.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = date, ["year"] = year });

    /// <summary>The date is before the newest document.</summary>
    /// <param name="date">The date.</param>
    /// <param name="lastDate">The newest date.</param>
    /// <param name="lastNumber">The newest number.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ChronologicalOrderViolated(DateOnly date, DateOnly lastDate, string lastNumber) =>
        new("chronological_order_violated", "The document cannot be dated before the newest one of the sequence.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["date"] = date, ["last_date"] = lastDate, ["last_number"] = lastNumber });

    /// <summary>The branch is not active.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException BranchInactive() =>
        new("branch_inactive", "The branch is not active.");

    /// <summary>The user cannot work on the branch.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException ActiveBranchForbidden() =>
        new("active_branch_forbidden", "You cannot work on this branch.");

    /// <summary>The activity is not active.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ActivityInactive() =>
        new("art36_activity_inactive", "The separate activity is not active.");

    /// <summary>The activities are the same.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException SameActivity() =>
        new("art36_same_activity", "to_activity_id", "The internal transfer needs two different separate activities.");

    /// <summary>The amount is not positive.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException AmountInvalid() =>
        new("amount_invalid", "taxable_amount", "The taxable amount must be greater than zero.");

    /// <summary>The rate is out of range.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException VatRateInvalid() =>
        new("vat_rate_invalid", "vat_rate", "The VAT rate must be greater than zero and at most 100.");

    /// <summary>No branch can issue the transfer.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException BranchRequiredForTransfer() =>
        new("branch_required_for_transfer", "branch_id", "Name the branch that issues the internal transfer.");

    /// <summary>No active register can take the line.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException VatSectionMissing() =>
        new("vat_section_missing", "The VAT register (sectional) to book the internal transfer is missing.");

    /// <summary>There is no active activity.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NoActivities() =>
        new("no_art36_activities", "No active separate activity: configure at least one.");

    /// <summary>The period does not exist for the periodicity.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PeriodInvalid() =>
        new("period_invalid", "period", "The period is not valid.");

    /// <summary>No geographic price list applies.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PriceListNotFound() =>
        new("price_list_not_found", "No geographic price list applies.", parameters: null);

    /// <summary>No list prices the product.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PriceNotFound() =>
        new("price_not_found", "No price found for the product in the applicable price lists.", parameters: null);

    /// <summary>The product does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ProductNotFound() =>
        new("product_not_found", "Product not found.", parameters: null);

    /// <summary>The list is the default list of a branch.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException PriceListInUse() =>
        new("price_list_in_use", "The price list is the default price list of a branch and cannot be deleted.");

    /// <summary>A product appears twice with the same quantity.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException OverrideDuplicate() =>
        new("override_duplicate", "overrides", "The same product appears twice with the same minimum quantity.");

    /// <summary>The per weight tier surcharge has no tier.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException WeightTiersRequired() =>
        new("weight_tiers_required", "transport_zone_weight_tiers", "The per weight tier surcharge needs at least one tier.");

    /// <summary>The percentage surcharge is out of range.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException SurchargePercentageInvalid() =>
        new("surcharge_percentage_invalid", "transport_zone_surcharge_value", "The surcharge percentage must be between 0 and 100.");

    /// <summary>The validity ends before it starts.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ValidityWindowInvalid() =>
        new("validity_window_invalid", "valid_to", "The end of validity precedes its start.");

    /// <summary>A reference rate is missing.</summary>
    /// <param name="from">The source currency.</param>
    /// <param name="to">The target currency.</param>
    /// <param name="date">The day.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ExchangeRateMissing(string from, string to, string date) =>
        new("exchange_rate_missing", "The exchange rate is missing.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["base"] = from, ["quote"] = to, ["from"] = from, ["to"] = to, ["date"] = date });

    /// <summary>A registry rule of the jurisdiction is broken.</summary>
    /// <param name="issue">The broken rule.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException Compliance(BranchIssue issue)
    {
        ArgumentNullException.ThrowIfNull(issue);
        return new FieldRuleViolationException(issue.Code, issue.Field, issue.Message);
    }
}
