// <copyright file="DmsFileReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Reads the plain file of a version from the encrypted vault.</summary>
/// <param name="blobs">The vault files.</param>
/// <param name="vault">The vault.</param>
/// <param name="tenant">The tenant.</param>
public sealed class DmsFileReader(IRepository<DmsBlob> blobs, IDmsVault vault, ITenantProvider tenant)
{
    /// <summary>Reads and decrypts the file of a version.</summary>
    /// <param name="version">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The version has no file in the vault.</exception>
    /// <exception cref="InvalidOperationException">The request has no tenant.</exception>
    public Task<DmsFileDto> ReadAsync(DmsDocumentVersion version, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(version);
        return ReadCoreAsync(version, cancellationToken);
    }

    private async Task<DmsFileDto> ReadCoreAsync(DmsDocumentVersion version, CancellationToken cancellationToken)
    {
        if (version.BlobId is not { } blobId)
        {
            throw DmsDocumentErrors.FileNotFound();
        }

        var blob = await blobs.GetByIdAsync(blobId, cancellationToken).ConfigureAwait(false) ?? throw DmsDocumentErrors.FileNotFound();
        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("The document manager needs a tenant.");
        var content = await vault.ReadAsync(tenantId, blob.StoragePath, cancellationToken).ConfigureAwait(false) ?? throw DmsDocumentErrors.FileNotFound();
        return new DmsFileDto(content, version.MimeType, version.OriginalName);
    }
}
