// <copyright file="PlmErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Plm.Common;

/// <summary>The errors of product lifecycle management (Laravel "plm_errors").</summary>
public static class PlmErrors
{
    /// <summary>The revision does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException RevisionNotFound() => new("plm_revision_not_found", "Item revision not found.", parameters: null);

    /// <summary>The label is taken.</summary>
    /// <param name="revision">The label.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RevisionExists(string revision) =>
        new(
            "plm_revision_exists",
            "revision",
            $"The revision {revision} already exists for this item.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["revision"] = revision });

    /// <summary>The item already has a released revision.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException ChangeOrderRequired() =>
        new("plm_change_order_required", "revision", "The item already has a released revision: release the new one by implementing a change order.");

    /// <summary>Only released revisions can be retired.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RevisionNotReleased() =>
        new("plm_revision_not_released", "revision", "Only a released revision can be made obsolete.");

    /// <summary>Only drafts can be changed or released.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException RevisionNotDraft() =>
        new("plm_revision_not_draft", "revision", "Only a draft revision can be changed or released.");

    /// <summary>A new revision starts as a draft.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InvalidInitialState() =>
        new("plm_revision_invalid_initial_state", "lifecycle_state", "A new revision cannot be created directly as released or obsolete.");

    /// <summary>The lifecycle move is not allowed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InvalidTransition() =>
        new("plm_revision_invalid_transition", "lifecycle_state", "Invalid revision lifecycle state transition.");

    /// <summary>The comparison needs two bills of materials.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException BomsRequired() =>
        new("plm_diff_boms_required", "bom_diff", "Select two valid revisions or BOMs to compare.");

    /// <summary>The compliance strategy does not exist.</summary>
    /// <param name="code">The requested code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException UnknownStrategy(string code) =>
        new(
            "plm_unknown_strategy",
            "strategy_code",
            $"Unsupported PLM compliance strategy {code}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>Technical document not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException DocumentNotFound() => new("plm_document_not_found", "Technical document not found.", parameters: null);

    /// <summary>The document file does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException DocumentFileNotFound() => new("plm_document_file_not_found", "The document file does not exist.", parameters: null);

    /// <summary>CAD import session not found.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException CadImportNotFound() => new("plm_cad_import_not_found", "CAD import session not found.", parameters: null);

    /// <summary>The revision belongs to another item.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentRevisionItemMismatch() =>
        new("plm_document_revision_item_mismatch", "revision_id", "The revision belongs to another item.");

    /// <summary>The document code sent is already used.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentCodeTaken(string code) =>
        new(
            "plm_document_code_taken",
            "code",
            $"The document code {code} is already used.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>The revision is released or obsolete: documents bound to it are frozen. Create a new revision through a change order.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentRevisionLocked() =>
        new("plm_document_revision_locked", "revision_id", "The revision is released or obsolete: documents bound to it are frozen. Create a new revision through a change order.");

    /// <summary>The document is in review: wait for the decision before adding a file.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentInReview() =>
        new("plm_document_in_review", "status", "The document is in review: wait for the decision before adding a file.");

    /// <summary>An approved document cannot be deleted: make it obsolete instead.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentApprovedCannotDelete() =>
        new("plm_document_approved_cannot_delete", "status", "An approved document cannot be deleted: make it obsolete instead.");

    /// <summary>Only a draft document with at least one file can be submitted.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentNotDraft() =>
        new("plm_document_not_draft", "status", "Only a draft document with at least one file can be submitted.");

    /// <summary>The document is not in review.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentNotInReview() =>
        new("plm_document_not_in_review", "status", "The document is not in review.");

    /// <summary>Only an approved document can be made obsolete.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentNotApproved() =>
        new("plm_document_not_approved", "status", "Only an approved document can be made obsolete.");

    /// <summary>The document is obsolete and cannot be changed.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentObsolete() =>
        new("plm_document_obsolete", "status", "The document is obsolete and cannot be changed.");

    /// <summary>These documents of the revision are not approved yet: sents.</summary>
    /// <param name="codes">The codes.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentsPendingApproval(string codes) =>
        new(
            "plm_document_pending_approval",
            "revision",
            $"These documents of the revision are not approved yet: {codes}.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["codes"] = codes });

    /// <summary>The stored file does not match its checksum: it may have been altered.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentChecksumMismatch() =>
        new("plm_document_checksum_mismatch", "file", "The stored file does not match its checksum: it may have been altered.");

    /// <summary>The file type of the file is not allowed.</summary>
    /// <param name="extension">The extension.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentExtensionNotAllowed(string extension) =>
        new(
            "plm_document_extension_not_allowed",
            "file",
            $"The file type \".{extension}\" is not allowed.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["extension"] = extension });

    /// <summary>The file is identical to the current version.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException DocumentIdenticalFile() =>
        new("plm_document_identical_file", "file", "The file is identical to the current version.");

    /// <summary>The CAD payload is empty.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CadEmptyPayload() =>
        new("plm_cad_empty_payload", "parts", "The CAD payload is empty.");

    /// <summary>No valid parts were found in the CAD export.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CadNoValidParts() =>
        new("plm_cad_no_valid_parts", "parts", "No valid parts were found in the CAD export.");

    /// <summary>The CAD XML payload is invalid.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CadInvalidXml() =>
        new("plm_cad_invalid_xml", "raw_payload", "The CAD XML payload is invalid.");

    /// <summary>The part code starting with sent is longer than 50 characters.</summary>
    /// <param name="code">The code.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CadCodeTooLong(string code) =>
        new(
            "plm_cad_code_too_long",
            "parts",
            $"The part code starting with {code} is longer than 50 characters.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = code });

    /// <summary>One import takes at most allowed parts.</summary>
    /// <param name="max">The max.</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CadTooManyParts(int max) =>
        new(
            "plm_cad_too_many_parts",
            "parts",
            $"One import takes at most {max.ToString(System.Globalization.CultureInfo.InvariantCulture)} parts.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["max"] = max });

    /// <summary>The import has already been committed to the manufacturing bill.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CadAlreadyCommitted() =>
        new("plm_cad_already_committed", "status", "The import has already been committed to the manufacturing bill.");

    /// <summary>The import has no product or no known first level components to commit.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException CadNothingToCommit() =>
        new("plm_cad_nothing_to_commit", "parts", "The import has no product or no known first level components to commit.");
}
