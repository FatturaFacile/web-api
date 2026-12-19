// <copyright file="DmsAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.DocumentManagement;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Writes what happens to the documents in the audit ledger.</summary>
/// <param name="ledger">The audit ledger.</param>
public sealed class DmsAudit(IAuditLedger ledger)
{
    /// <summary>The module code of the entries.</summary>
    public const string ModuleCode = "DOCUMENTS";

    /// <summary>The resource type of the entries of a document.</summary>
    public const string ResourceType = nameof(DmsDocument);

    /// <summary>A document was uploaded.</summary>
    public const string Created = "DMS_DOCUMENT_CREATED";

    /// <summary>A document was scanned.</summary>
    public const string Captured = "DMS_DOCUMENT_CAPTURED";

    /// <summary>A document was imported from an attachment.</summary>
    public const string Imported = "DMS_DOCUMENT_IMPORTED";

    /// <summary>A document was changed.</summary>
    public const string Updated = "DMS_DOCUMENT_UPDATED";

    /// <summary>A document was deleted.</summary>
    public const string Deleted = "DMS_DOCUMENT_DELETED";

    /// <summary>A document was checked out.</summary>
    public const string CheckedOut = "DMS_DOCUMENT_CHECKED_OUT";

    /// <summary>A document was checked in.</summary>
    public const string CheckedIn = "DMS_DOCUMENT_CHECKED_IN";

    /// <summary>A check-out was cancelled.</summary>
    public const string CheckOutCancelled = "DMS_DOCUMENT_CHECKOUT_CANCELLED";

    /// <summary>An approval was requested.</summary>
    public const string ApprovalRequested = "DMS_APPROVAL_REQUESTED";

    /// <summary>A version was added.</summary>
    public const string VersionAdded = "DMS_VERSION_ADDED";

    /// <summary>The file of a version was downloaded.</summary>
    public const string VersionDownloaded = "DMS_VERSION_DOWNLOADED";

    /// <summary>The file of a version was shown in the browser.</summary>
    public const string VersionPreviewed = "DMS_VERSION_PREVIEWED";

    /// <summary>A legal hold was placed.</summary>
    public const string LegalHoldPlaced = "DMS_LEGAL_HOLD_PLACED";

    /// <summary>A legal hold was released.</summary>
    public const string LegalHoldReleased = "DMS_LEGAL_HOLD_RELEASED";

    /// <summary>A document was linked to a record.</summary>
    public const string Linked = "DMS_DOCUMENT_LINKED";

    /// <summary>A link was removed.</summary>
    public const string Unlinked = "DMS_DOCUMENT_UNLINKED";

    /// <summary>A document was uploaded into the dossier of a record.</summary>
    public const string DossierUploaded = "DMS_DOSSIER_UPLOADED";

    /// <summary>The text of a document was read.</summary>
    public const string OcrRun = "DMS_OCR_RUN";

    /// <summary>Fields were proposed for a document.</summary>
    public const string ExtractionProposed = "DMS_EXTRACTION_PROPOSED";

    /// <summary>An earlier version was restored as the current one.</summary>
    public const string VersionRestored = "DMS_VERSION_RESTORED";

    /// <summary>A person confirmed the fields proposed for a document.</summary>
    public const string ExtractionConfirmed = "DMS_EXTRACTION_CONFIRMED";

    /// <summary>A person rejected the fields proposed for a document.</summary>
    public const string ExtractionRejected = "DMS_EXTRACTION_REJECTED";

    /// <summary>Records an event of a document.</summary>
    /// <param name="action">The action.</param>
    /// <param name="document">The document.</param>
    /// <param name="before">The values before the change.</param>
    /// <param name="after">The values after the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendAsync(
        string action,
        DmsDocument document,
        IReadOnlyDictionary<string, object?>? before,
        IReadOnlyDictionary<string, object?>? after,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, ResourceType, document.Id.ToString("D"), before, after), cancellationToken);
    }
}
