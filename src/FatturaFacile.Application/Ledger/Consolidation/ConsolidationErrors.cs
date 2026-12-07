// <copyright file="ConsolidationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// The errors of the consolidation groups. The codes are the keys under "problems" in the translations.
/// </summary>
public static class ConsolidationErrors
{
    /// <summary>
    /// The code of a group that does not exist (or belongs to another tenant).
    /// </summary>
    public const string GroupNotFound = "consolidation_group_not_found";

    /// <summary>
    /// The code of a member that is not in the group.
    /// </summary>
    public const string MemberNotFound = "consolidation_member_not_found";

    /// <summary>
    /// The code of an intercompany relation that does not exist.
    /// </summary>
    public const string RelationNotFound = "intercompany_relation_not_found";

    /// <summary>
    /// The code of an intercompany account mapping that does not exist.
    /// </summary>
    public const string IntercompanyMappingNotFound = "intercompany_mapping_not_found";

    /// <summary>
    /// The code of a group account mapping that does not exist.
    /// </summary>
    public const string AccountMappingNotFound = "consolidation_account_mapping_not_found";

    /// <summary>
    /// The code of an acquisition that does not exist.
    /// </summary>
    public const string AcquisitionNotFound = "consolidation_acquisition_not_found";

    /// <summary>
    /// The code of a consolidation run that does not exist.
    /// </summary>
    public const string RunNotFound = "consolidation_run_not_found";

    /// <summary>
    /// The code of an intragroup dividend that does not exist.
    /// </summary>
    public const string DividendNotFound = "intragroup_dividend_not_found";

    /// <summary>
    /// The code of an intragroup transaction that does not exist.
    /// </summary>
    public const string TransactionNotFound = "intragroup_transaction_not_found";

    /// <summary>
    /// The code of the refusal to remove a locked run.
    /// </summary>
    public const string RunLocked = "consolidation_run_locked";

    /// <summary>
    /// The code of the refusal to lock a run that is locked already.
    /// </summary>
    public const string RunAlreadyLocked = "consolidation_run_already_locked";

    /// <summary>
    /// The code of the refusal to remove a group that has a locked run.
    /// </summary>
    public const string GroupHasLockedRun = "consolidation_group_has_locked_run";

    /// <summary>
    /// The message of a fiscal period that does not exist.
    /// </summary>
    public const string PeriodInvalidMessage = "The selected fiscal period id is invalid.";

    /// <summary>
    /// The message of a relation that is not a relation of the group.
    /// </summary>
    public const string RelationInvalidMessage = "The selected relation id is invalid.";

    /// <summary>
    /// The message of a group that cannot be consolidated because it is not active.
    /// </summary>
    public const string GroupInactiveMessage = "The consolidation group is not active.";

    /// <summary>
    /// The message of a group that cannot be consolidated because it has no members.
    /// </summary>
    public const string GroupEmptyMessage = "The consolidation group has no members.";

    /// <summary>
    /// The message of a member the signed-in user cannot read any more.
    /// </summary>
    public const string MemberInaccessibleMessage = "A member of the group is not accessible any more.";

    /// <summary>
    /// The message of a group that needs a group account mapping for every account of its members.
    /// </summary>
    public const string MappingRequiredMessage = "Every account of the members needs a group account mapping.";

    /// <summary>
    /// The message of a group name that is already used.
    /// </summary>
    public const string NameTakenMessage = "The name has already been taken.";

    /// <summary>
    /// The message of a tenant that cannot be a member of a group: it does not exist or the user has no access to it.
    /// </summary>
    public const string TenantInvalidMessage = "The selected member tenant id is invalid.";

    /// <summary>
    /// The message of a tenant that is already a member of the group.
    /// </summary>
    public const string MemberTakenMessage = "The tenant is already a member of the group.";

    /// <summary>
    /// The message of a tenant that is not a member of the group.
    /// </summary>
    public const string NotAMemberMessage = "The selected tenant is not a member of the group.";

    /// <summary>
    /// The message of an account that is already mapped for a member.
    /// </summary>
    public const string AccountMappedMessage = "The account has already been mapped for this member.";

    /// <summary>
    /// Builds the error of a group that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException MissingGroup() =>
        new(GroupNotFound, "The consolidation group does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a member that is not in the group.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException MissingMember() =>
        new(MemberNotFound, "The member does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of an intercompany relation that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException MissingRelation() =>
        new(RelationNotFound, "The intercompany relation does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of an intercompany account mapping that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException MissingIntercompanyMapping() =>
        new(IntercompanyMappingNotFound, "The intercompany account mapping does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a group account mapping that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException MissingAccountMapping() =>
        new(AccountMappingNotFound, "The account mapping does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of an acquisition that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException MissingAcquisition() =>
        new(AcquisitionNotFound, "The acquisition does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of a consolidation run that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException MissingRun() =>
        new(RunNotFound, "The consolidation run does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of an intragroup dividend that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException MissingDividend() =>
        new(DividendNotFound, "The intragroup dividend does not exist.", parameters: null);

    /// <summary>
    /// Builds the error of an intragroup transaction that does not exist.
    /// </summary>
    /// <returns>The error (404).</returns>
    public static EntityNotFoundException MissingTransaction() =>
        new(TransactionNotFound, "The intragroup transaction does not exist.", parameters: null);

    /// <summary>
    /// Builds the refusal to remove a locked run.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException LockedRun() =>
        new(RunLocked, "A locked consolidation run cannot be deleted.");

    /// <summary>
    /// Builds the refusal to lock a run that is locked already.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException AlreadyLockedRun() =>
        new(RunAlreadyLocked, "The consolidation run is locked already.");

    /// <summary>
    /// Builds the refusal to remove a group that has a locked run.
    /// </summary>
    /// <returns>The error (409).</returns>
    public static ConflictException LockedRunInGroup() =>
        new(GroupHasLockedRun, "A consolidation group with a locked run cannot be deleted.");

    /// <summary>
    /// Builds the validation error of a field.
    /// </summary>
    /// <param name="field">The field.</param>
    /// <param name="message">The message.</param>
    /// <returns>The error (422).</returns>
    public static RequestValidationException Invalid(string field, string message) =>
        RequestValidationException.ForField(field, message);
}
