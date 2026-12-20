// <copyright file="TrustAudit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Writes what happens in the preservation archive in the audit ledger.</summary>
/// <param name="ledger">The audit ledger.</param>
public sealed class TrustAudit(IAuditLedger ledger)
{
    /// <summary>The module code of the entries.</summary>
    public const string ModuleCode = "DOCUMENT_TRUST";

    /// <summary>A document was handed to the preservation.</summary>
    public const string Preserved = "PRESERVATION_DOCUMENT_PRESERVED";

    /// <summary>A disposal was proposed.</summary>
    public const string DisposalProposed = "PRESERVATION_DISPOSAL_PROPOSED";

    /// <summary>A disposal was approved.</summary>
    public const string DisposalApproved = "PRESERVATION_DISPOSAL_APPROVED";

    /// <summary>A disposal was rejected.</summary>
    public const string DisposalRejected = "PRESERVATION_DISPOSAL_REJECTED";

    /// <summary>A disposal was executed.</summary>
    public const string DisposalExecuted = "PRESERVATION_DISPOSAL_EXECUTED";

    /// <summary>A package was created.</summary>
    public const string PackageCreated = "PRESERVATION_PACKAGE_CREATED";

    /// <summary>An open package was deleted.</summary>
    public const string PackageDeleted = "PRESERVATION_PACKAGE_DELETED";

    /// <summary>A package was closed and sealed.</summary>
    public const string PackageClosed = "PRESERVATION_PACKAGE_CLOSED";

    /// <summary>A document was added to a package.</summary>
    public const string ItemAdded = "PRESERVATION_ITEM_ADDED";

    /// <summary>A document was removed from a package.</summary>
    public const string ItemRemoved = "PRESERVATION_ITEM_REMOVED";

    /// <summary>A legal hold was placed on a package.</summary>
    public const string HoldPlaced = "PRESERVATION_LEGAL_HOLD_PLACED";

    /// <summary>A legal hold was released.</summary>
    public const string HoldReleased = "PRESERVATION_LEGAL_HOLD_RELEASED";

    /// <summary>A package was verified.</summary>
    public const string PackageVerified = "PRESERVATION_PACKAGE_VERIFIED";

    /// <summary>The settings of the archive were saved.</summary>
    public const string SettingsUpdated = "PRESERVATION_SETTINGS_UPDATED";

    /// <summary>A book or the payslips of a month were sealed.</summary>
    public const string Sealed = "PRESERVATION_SEALED";

    /// <summary>The signing settings were saved.</summary>
    public const string SigningSettingsUpdated = "DOCUMENT_SIGNING_SETTINGS_UPDATED";

    /// <summary>A document was signed.</summary>
    public const string DocumentSigned = "DOCUMENT_SIGNED";

    /// <summary>A signature was verified.</summary>
    public const string SignatureVerified = "DOCUMENT_SIGNATURE_VERIFIED";

    /// <summary>Records an event of a preserved document.</summary>
    /// <param name="action">The action.</param>
    /// <param name="record">The record.</param>
    /// <param name="after">The values after the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendRecordAsync(string action, PreservationRecord record, IReadOnlyDictionary<string, object?> after, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(record);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, nameof(PreservationRecord), record.Id.ToString("D"), Before: null, after), cancellationToken);
    }

    /// <summary>Records an event of a disposal proposal.</summary>
    /// <param name="action">The action.</param>
    /// <param name="proposal">The proposal.</param>
    /// <param name="before">The values before the change.</param>
    /// <param name="after">The values after the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendProposalAsync(
        string action,
        PreservationDisposalProposal proposal,
        IReadOnlyDictionary<string, object?>? before,
        IReadOnlyDictionary<string, object?>? after,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(proposal);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, nameof(PreservationDisposalProposal), proposal.Id.ToString("D"), before, after), cancellationToken);
    }

    /// <summary>Records an event of a package.</summary>
    /// <param name="action">The action.</param>
    /// <param name="package">The package.</param>
    /// <param name="before">The values before the change.</param>
    /// <param name="after">The values after the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendPackageAsync(
        string action,
        PreservationPackage package,
        IReadOnlyDictionary<string, object?>? before,
        IReadOnlyDictionary<string, object?>? after,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(package);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, nameof(PreservationPackage), package.Id.ToString("D"), before, after), cancellationToken);
    }

    /// <summary>Records a change of the settings of the archive.</summary>
    /// <param name="setting">The settings.</param>
    /// <param name="before">The values before the change.</param>
    /// <param name="after">The values after the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendSettingsAsync(
        PreservationSetting setting,
        IReadOnlyDictionary<string, object?> before,
        IReadOnlyDictionary<string, object?> after,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, SettingsUpdated, nameof(PreservationSetting), setting.Id.ToString("D"), before, after), cancellationToken);
    }

    /// <summary>Records a change of the signing settings.</summary>
    /// <param name="setting">The settings.</param>
    /// <param name="before">The values before the change.</param>
    /// <param name="after">The values after the change.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendSigningSettingsAsync(
        DocumentSigningSetting setting,
        IReadOnlyDictionary<string, object?> before,
        IReadOnlyDictionary<string, object?> after,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(setting);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, SigningSettingsUpdated, nameof(DocumentSigningSetting), setting.Id.ToString("D"), before, after), cancellationToken);
    }

    /// <summary>Records an event of a signature.</summary>
    /// <param name="action">The action.</param>
    /// <param name="signature">The signature.</param>
    /// <param name="after">The values after the event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AppendSignatureAsync(string action, DocumentSignature signature, IReadOnlyDictionary<string, object?> after, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(signature);
        return ledger.AppendAsync(new AppendAuditEntry(ModuleCode, action, nameof(DocumentSignature), signature.Id.ToString("D"), Before: null, after), cancellationToken);
    }
}
