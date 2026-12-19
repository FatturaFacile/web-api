// <copyright file="DmsLibrary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Puts the files of the documents into the encrypted vault and records their versions.</summary>
/// <param name="versions">The versions.</param>
/// <param name="blobs">The vault files.</param>
/// <param name="vault">The encrypted vault.</param>
/// <param name="quota">The storage quota.</param>
/// <param name="access">The access rules.</param>
/// <param name="tenant">The tenant.</param>
/// <param name="currentUser">The current user.</param>
public sealed class DmsLibrary(
    IRepository<DmsDocumentVersion> versions,
    IRepository<DmsBlob> blobs,
    IDmsVault vault,
    DmsQuota quota,
    DmsAccess access,
    ITenantProvider tenant,
    ICurrentUserService currentUser)
{
    private readonly List<string> _stored = [];

    /// <summary>Computes the SHA-256 of a file.</summary>
    /// <param name="upload">The file.</param>
    /// <returns>The hash in lower case hexadecimal.</returns>
    public static string Hash(DmsUpload upload)
    {
        ArgumentNullException.ThrowIfNull(upload);
        return Convert.ToHexStringLower(SHA256.HashData(upload.Content.Span));
    }

    /// <summary>Fails when a document the viewer sees already has a current file with the same content.</summary>
    /// <param name="sha256">The hash of the new file.</param>
    /// <param name="viewer">Who uploads.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">A duplicate exists.</exception>
    public Task EnsureNotDuplicateAsync(string sha256, DmsViewer viewer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(viewer);
        return EnsureNotDuplicateCoreAsync(sha256, viewer, cancellationToken);
    }

    /// <summary>Stores a file as the next version of a document.</summary>
    /// <param name="document">The document, already added or tracked.</param>
    /// <param name="upload">The file, already validated.</param>
    /// <param name="contentType">The content type of the file.</param>
    /// <param name="info">The comment, source and origin of the version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new version.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The quota would be exceeded.</exception>
    /// <exception cref="InvalidOperationException">The request has no tenant.</exception>
    public Task<DmsDocumentVersion> AddVersionAsync(DmsDocument document, DmsUpload upload, string contentType, DmsVersionInfo info, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(upload);
        ArgumentNullException.ThrowIfNull(info);
        return AddVersionCoreAsync(document, upload, contentType, info, cancellationToken);
    }

    /// <summary>Removes the vault files stored by this instance, after a failed save.</summary>
    /// <returns>A task.</returns>
    public async Task DiscardAsync()
    {
        foreach (var path in _stored)
        {
            await vault.DeleteAsync(path).ConfigureAwait(false);
        }

        _stored.Clear();
    }

    private async Task EnsureNotDuplicateCoreAsync(string sha256, DmsViewer viewer, CancellationToken cancellationToken)
    {
        var visible = await access.VisibleDocumentsAsync(viewer, cancellationToken).ConfigureAwait(false);
        var hashes = versions.Query().Where(v => v.Sha256 == sha256);
        if (visible.Any(d => hashes.Any(v => v.DocumentId == d.Id && v.VersionNumber == d.CurrentVersion)))
        {
            throw DmsDocumentErrors.Duplicate();
        }
    }

    private async Task<DmsDocumentVersion> AddVersionCoreAsync(DmsDocument document, DmsUpload upload, string contentType, DmsVersionInfo info, CancellationToken cancellationToken)
    {
        await quota.EnsureRoomAsync(upload.Content.Length, cancellationToken).ConfigureAwait(false);
        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("The document manager needs a tenant.");
        var sha256 = Hash(upload);
        var receipt = await vault.StoreAsync(tenantId, upload.Content, cancellationToken).ConfigureAwait(false);
        _stored.Add(receipt.StoragePath);
        var blob = new DmsBlob
        {
            StoragePath = receipt.StoragePath,
            Sha256 = sha256,
            SizeBytes = upload.Content.Length,
            EncryptedSizeBytes = receipt.EncryptedSizeBytes,
            Algorithm = receipt.Algorithm,
            KeyVersion = receipt.KeyVersion,
        };
        await blobs.AddAsync(blob, cancellationToken).ConfigureAwait(false);
        var version = new DmsDocumentVersion
        {
            DocumentId = document.Id,
            VersionNumber = document.CurrentVersion + 1,
            BlobId = blob.Id,
            AttachmentId = info.AttachmentId,
            OriginalName = DmsFileRules.NameOf(upload.FileName),
            MimeType = contentType,
            SizeBytes = upload.Content.Length,
            Sha256 = sha256,
            Comment = info.Comment,
            UploadedBy = currentUser.UserId,
            Source = info.Source,
            CaptureMetadataJson = info.CaptureMetadataJson,
        };
        await versions.AddAsync(version, cancellationToken).ConfigureAwait(false);
        document.CurrentVersion = version.VersionNumber;
        document.SearchText = $"{document.Title} {document.DocumentType} {version.OriginalName}".ToLowerInvariant();
        return version;
    }
}
