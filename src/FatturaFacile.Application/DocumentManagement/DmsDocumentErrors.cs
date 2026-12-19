// <copyright file="DmsDocumentErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The business errors of the documents, their versions and their check-out.</summary>
public static class DmsDocumentErrors
{
    /// <summary>Only the roles that see confidential documents may classify documents.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException CannotClassify() =>
        new("dms_cannot_classify", "Your role cannot mark a document as confidential or not.");

    /// <summary>Only a manager or the author reads the audit trail of a document.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException AuditTrailForbidden() =>
        new("dms_audit_trail_forbidden", "Only owners, administrators and the author can read the audit trail of a document.");

    /// <summary>Only the holder of the lock or a manager can release it.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException CannotReleaseLock() =>
        new("dms_cannot_release_lock", "Only the user who checked the document out or an administrator can release it.");

    /// <summary>A document with the same content already exists.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException Duplicate() =>
        new("dms_duplicate_document", "A document with the same content already exists.");

    /// <summary>A request is already waiting for a decision on the document.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ApprovalAlreadyPending() =>
        new("dms_approval_already_pending", "An approval request is already pending on this document.");

    /// <summary>The file is missing, too big or not of an accepted type.</summary>
    /// <param name="field">The field of the file.</param>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException FileRejected(string field) =>
        new("dms_file_rejected", field, "The file is missing, too large or not of an accepted type.");

    /// <summary>The company has no room left for the file.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException QuotaExceeded() =>
        new("dms_quota_exceeded", "file", "The storage quota of the company would be exceeded.");

    /// <summary>The folder does not exist or is closed to the role of the caller.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException FolderInvalid() =>
        new("dms_folder_invalid", "folder_id", "The selected folder is invalid.");

    /// <summary>The attachment to import does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException AttachmentNotFound() =>
        new("dms_attachment_not_found", "Attachment not found.", parameters: null);

    /// <summary>The template of an approval request does not exist, is switched off or is meant for another type of document.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException TemplateInvalid() =>
        new("dms_template_invalid", "template_id", "The selected approval template is invalid for this document.");

    /// <summary>A document without a file cannot be approved.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException NothingToApprove() =>
        new("dms_nothing_to_approve", "id", "The document has no file to approve.");

    /// <summary>Somebody else holds the lock of the document.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException CheckedOutByOther() =>
        new("dms_checked_out", "id", "The document is checked out by another user.");

    /// <summary>The document is not checked out.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException NotCheckedOut() =>
        new("dms_not_checked_out", "id", "The document is not checked out.");

    /// <summary>A legal hold freezes the document.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LegalHold() =>
        new("dms_legal_hold", "id", "A legal hold freezes this document.");

    /// <summary>The retention period of the document has not ended.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException RetentionActive() =>
        new("dms_retention_active", "id", "The retention period of this document has not ended.");

    /// <summary>The document has no file yet.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException NoFile() =>
        new("dms_no_file", "id", "The document has no file.");

    /// <summary>The type of the record to link is not one the document manager knows.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LinkTypeInvalid() =>
        new("dms_link_type_invalid", "linkable_type", "The selected linkable type is invalid.");

    /// <summary>The record to link does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException LinkTargetNotFound() =>
        new("dms_link_target_not_found", "linkable_id", "The record to link does not exist.");

    /// <summary>The type of the file cannot be shown in the browser.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException PreviewUnavailable() =>
        new("dms_preview_unavailable", "version_id", "This type of file cannot be previewed; download it instead.");

    /// <summary>The version does not exist on the document.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException VersionNotFound() =>
        new("dms_version_not_found", "Version not found.", parameters: null);

    /// <summary>The link does not exist on the document.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException LinkNotFound() =>
        new("dms_link_not_found", "Link not found.", parameters: null);

    /// <summary>The text of the document was never read.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException OcrNotFound() =>
        new("dms_ocr_not_found", "The document has no OCR job yet.", parameters: null);

    /// <summary>The version has no file in the vault.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException FileNotFound() =>
        new("dms_file_not_found", "The file of this version is not in the vault.", parameters: null);

    /// <summary>The OCR job does not exist or belongs to a document the caller cannot see.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException OcrJobNotFound() =>
        new("dms_ocr_job_not_found", "OCR job not found.", parameters: null);

    /// <summary>The extraction does not exist or belongs to a document the caller cannot see.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ExtractionNotFound() =>
        new("dms_extraction_not_found", "Extraction not found.", parameters: null);

    /// <summary>The extraction is no longer waiting for a decision.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ExtractionNotPending() =>
        new("dms_extraction_not_pending", "id", "This extraction was already decided or has no proposed fields.");

    /// <summary>The type of the dossier is unknown or the record does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DossierNotFound() =>
        new("dms_dossier_not_found", "Dossier not found.", parameters: null);

    /// <summary>The version to restore is already the current one.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException VersionIsCurrent() =>
        new("dms_version_is_current", "The version is already the current one.");
}
