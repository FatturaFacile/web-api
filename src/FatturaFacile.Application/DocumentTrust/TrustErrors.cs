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

    /// <summary>The package is no longer open, so its content cannot change.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException PackageNotOpen() =>
        new("preservation_package_not_open", "Only an open package can be changed.");

    /// <summary>The package is not closed, so it has no seal to check or export.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException PackageNotClosed() =>
        new("preservation_package_not_closed", "Only a closed package can be verified or exported.");

    /// <summary>The package has no document to seal.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException PackageEmpty() =>
        new("preservation_package_empty", "A package without documents cannot be closed.");

    /// <summary>The document is not in the package.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ItemNotFound() =>
        new("preservation_item_not_found", "Document not found in the package.", parameters: null);

    /// <summary>The document is in the package already.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ItemDuplicate() =>
        new("preservation_item_duplicate", "This document is already in the package.");

    /// <summary>Only the document manager can feed a package.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException SourceUnsupported() =>
        new("preservation_source_unsupported", "Only packages of document manager documents can take documents through this route.");

    /// <summary>The package is under a legal hold already.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException HoldActive() =>
        new("preservation_hold_active", "The package is under legal hold already.");

    /// <summary>The package was disposed of, so nothing can be held.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException PackageDisposed() =>
        new("preservation_package_disposed", "The package was disposed of.");

    /// <summary>The sealed content of the package changed, so it cannot be exported.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException IntegrityFailed() =>
        new("preservation_package_integrity", "The integrity check of the package failed, so it cannot be exported.");

    /// <summary>The package is under legal hold, so it cannot be deleted.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException PackageHeld() =>
        new("preservation_package_held", "A package under legal hold cannot be deleted.");

    /// <summary>The signature does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SignatureNotFound() =>
        new("document_signature_not_found", "Signature not found.", parameters: null);

    /// <summary>The company chose to sign with its certificate, but the certificate cannot sign.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException SigningNotConfigured() =>
        new("document_signing_not_configured", "The signing certificate of the company is missing or cannot sign.");

    /// <summary>The certificate of the company has expired.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException CertificateExpired() =>
        new("document_signing_certificate_expired", "The signing certificate of the company has expired.");

    /// <summary>The package does not take the sealed document.</summary>
    /// <param name="documentClass">The class the seal needs.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException SealClassMismatch(string documentClass) =>
        new("preservation_seal_class_mismatch", "The package is not a package of the class " + documentClass + ".");

    /// <summary>There is nothing to seal.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NothingToSeal() =>
        new("preservation_seal_nothing", "There is nothing to seal for this period.");
}
