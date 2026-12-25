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

    /// <summary>A registry rule of the jurisdiction is broken.</summary>
    /// <param name="issue">The broken rule.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException Compliance(BranchIssue issue)
    {
        ArgumentNullException.ThrowIfNull(issue);
        return new FieldRuleViolationException(issue.Code, issue.Field, issue.Message);
    }
}
