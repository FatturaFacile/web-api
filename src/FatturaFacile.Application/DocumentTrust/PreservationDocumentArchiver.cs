// <copyright file="PreservationDocumentArchiver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>Hashes the current file of a document of the document manager and copies it into the vault of the preservation archive.</summary>
/// <param name="versions">The versions of the documents.</param>
/// <param name="reader">The reader of the files.</param>
/// <param name="vault">The vault.</param>
/// <param name="tenant">The tenant provider.</param>
public sealed class PreservationDocumentArchiver(IRepository<DmsDocumentVersion> versions, DmsFileReader reader, IDmsVault vault, ITenantProvider tenant)
{
    /// <summary>Copies the current file of a document into the vault and builds the item that keeps it; the caller adds the item, saves, and deletes the vault file when saving fails.</summary>
    /// <param name="package">The package the item belongs to.</param>
    /// <param name="document">The document.</param>
    /// <param name="sequence">The place of the item in the package.</param>
    /// <param name="details">The details the document is searched by.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item, not yet stored.</returns>
    public Task<PreservationItem> ArchiveAsync(PreservationPackage package, DmsDocument document, int sequence, PreservationItemDetails details, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(package);
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(details);
        return ArchiveCoreAsync(package, document, sequence, details, cancellationToken);
    }

    private async Task<PreservationItem> ArchiveCoreAsync(PreservationPackage package, DmsDocument document, int sequence, PreservationItemDetails details, CancellationToken cancellationToken)
    {
        var number = document.CurrentVersion;
        var documentId = document.Id;
        var version = (await versions.ListAsync(v => v.DocumentId == documentId && v.VersionNumber == number, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw DmsDocumentErrors.FileNotFound();
        var file = await reader.ReadAsync(version, cancellationToken).ConfigureAwait(false);
        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("The preservation archive needs a tenant.");
        var receipt = await vault.StoreAsync(tenantId, file.Content, cancellationToken).ConfigureAwait(false);
        return new PreservationItem
        {
            PackageId = package.Id,
            Sequence = sequence,
            DocumentClass = package.DocumentClass,
            SourceType = PreservationSourceTypes.Document,
            SourceId = documentId,
            FileName = version.OriginalName,
            MimeType = version.MimeType,
            SizeBytes = file.Content.Length,
            Sha256 = Convert.ToHexStringLower(SHA256.HashData(file.Content.Span)),
            StoragePath = receipt.StoragePath,
            DocumentType = document.DocumentType,
            DocumentDate = details.DocumentDate,
            DocumentNumber = details.DocumentNumber,
            CounterpartName = details.CounterpartName,
            CounterpartVatNumber = details.CounterpartVatNumber,
            MetadataJson = PreservationJson.Write(new Dictionary<string, object?>(StringComparer.Ordinal) { ["title"] = document.Title, ["version"] = number }),
        };
    }
}
