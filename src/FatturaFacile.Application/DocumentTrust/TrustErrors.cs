// <copyright file="TrustErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The business errors of the preservation archive.</summary>
public static class TrustErrors
{
    /// <summary>Only owners and administrators may do this.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException Forbidden() =>
        new("preservation_forbidden", "Only owners and administrators can do this.");

    /// <summary>The person who proposed a disposal cannot approve it.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException SameUser() =>
        new("preservation_disposal_same_user", "The person who proposed the disposal cannot approve it.");

    /// <summary>The package does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PackageNotFound() =>
        new("preservation_package_not_found", "Preservation package not found.", parameters: null);

    /// <summary>The disposal proposal does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ProposalNotFound() =>
        new("preservation_proposal_not_found", "Disposal proposal not found.", parameters: null);

    /// <summary>The proposal was already decided.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ProposalNotPending() =>
        new("preservation_proposal_not_pending", "This disposal proposal is no longer pending.");

    /// <summary>The proposal is not approved, so it cannot be executed.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ProposalNotApproved() =>
        new("preservation_proposal_not_approved", "Only an approved disposal proposal can be executed.");

    /// <summary>The package cannot be disposed of.</summary>
    /// <param name="reason">Why, one of <see cref="DisposalBlocks"/>.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NotEligible(string reason) => reason switch
    {
        DisposalBlocks.LegalHold => new("preservation_disposal_legal_hold", "The package is under legal hold."),
        DisposalBlocks.ProposalOpen => new("preservation_disposal_proposal_open", "A disposal of this package is already proposed."),
        DisposalBlocks.RetentionRunning => new("preservation_disposal_retention_running", "The retention of the package is not over yet."),
        _ => new("preservation_disposal_not_closed", "Only a closed package with a retention date can be disposed of."),
    };
}
