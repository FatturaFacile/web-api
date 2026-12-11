// <copyright file="RebateErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// The errors of the rebates module (Laravel "rebate_errors" dictionary): every code is the key "problems.&lt;code&gt;" of the
/// translations.
/// </summary>
public static class RebateErrors
{
    /// <summary>The code of an agreement that does not exist.</summary>
    public const string AgreementNotFoundCode = "rebates_agreement_not_found";

    /// <summary>The code of a contribution that does not exist.</summary>
    public const string ContributionNotFoundCode = "rebates_contribution_not_found";

    /// <summary>The code of a structural change of an agreement that is no longer a draft.</summary>
    public const string AgreementLockedCode = "rebates_agreement_locked";

    /// <summary>The code of a change made on an outdated version of an agreement.</summary>
    public const string AgreementVersionConflictCode = "rebates_agreement_version_conflict";

    /// <summary>The code of an end date before the start date.</summary>
    public const string AgreementPeriodCode = "rebates_agreement_period";

    /// <summary>The code of the activation of an agreement that is not a draft.</summary>
    public const string AgreementNotDraftCode = "rebates_agreement_not_draft";

    /// <summary>The code of the activation of a tiered agreement without tiers.</summary>
    public const string AgreementTiersRequiredCode = "rebates_agreement_tiers_required";

    /// <summary>The code of the activation of a fixed bonus agreement without target or amount.</summary>
    public const string AgreementBonusRequiredCode = "rebates_agreement_bonus_required";

    /// <summary>The code of the activation of a marketing agreement without contributions.</summary>
    public const string AgreementContributionsRequiredCode = "rebates_agreement_contributions_required";

    /// <summary>The code of the closure of an agreement that is not active.</summary>
    public const string AgreementNotActiveCode = "rebates_agreement_not_active";

    /// <summary>The code of the deletion of an agreement that is not a draft.</summary>
    public const string AgreementDeleteDraftOnlyCode = "rebates_agreement_delete_draft_only";

    /// <summary>The code of a contribution added to a closed agreement.</summary>
    public const string ContributionAgreementClosedCode = "rebates_contribution_agreement_closed";

    /// <summary>The code of a change of a contribution that is no longer planned.</summary>
    public const string ContributionLockedCode = "rebates_contribution_locked";

    /// <summary>Gets the error of an agreement that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException AgreementNotFound() => new(AgreementNotFoundCode, "The rebate agreement does not exist.", parameters: null);

    /// <summary>Gets the error of a contribution that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException ContributionNotFound() => new(ContributionNotFoundCode, "The contribution does not exist.", parameters: null);

    /// <summary>Gets the error of a structural change of an agreement that is no longer a draft.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementLocked() =>
        new(AgreementLockedCode, "agreement", "Only the name, the notes and the end date of an agreement that is no longer a draft can be changed.");

    /// <summary>Gets the error of a change made on an outdated version.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementVersionConflict() =>
        new(AgreementVersionConflictCode, "version", "The agreement was changed by someone else. Reload it and try again.");

    /// <summary>Gets the error of an end date before the start date.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementPeriod() =>
        new(AgreementPeriodCode, "ends_on", "The end date cannot be before the start date.");

    /// <summary>Gets the error of the activation of an agreement that is not a draft.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementNotDraft() =>
        new(AgreementNotDraftCode, "agreement", "Only a draft agreement can be activated.");

    /// <summary>Gets the error of the activation of a tiered agreement without tiers.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementTiersRequired() =>
        new(AgreementTiersRequiredCode, "tiers", "Add at least one tier before activating the agreement.");

    /// <summary>Gets the error of the activation of a fixed bonus agreement without target or amount.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementBonusRequired() =>
        new(AgreementBonusRequiredCode, "fixed_bonus_target", "Enter the target and the amount of the fixed bonus.");

    /// <summary>Gets the error of the activation of a marketing agreement without contributions.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementContributionsRequired() =>
        new(AgreementContributionsRequiredCode, "contributions", "Add at least one contribution before activating the agreement.");

    /// <summary>Gets the error of the closure of an agreement that is not active.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementNotActive() =>
        new(AgreementNotActiveCode, "agreement", "The agreement is not active.");

    /// <summary>Gets the error of the deletion of an agreement that is not a draft.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException AgreementDeleteDraftOnly() =>
        new(AgreementDeleteDraftOnlyCode, "agreement", "Only a draft agreement without accruals can be deleted.");

    /// <summary>Gets the error of a contribution added to a closed agreement.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ContributionAgreementClosed() =>
        new(ContributionAgreementClosedCode, "agreement", "The agreement is closed: contributions can no longer be added.");

    /// <summary>Gets the error of a change of a contribution that is no longer planned.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException ContributionLocked() =>
        new(ContributionLockedCode, "contribution", "Only a planned contribution can be changed or removed.");
}
