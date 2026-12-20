// <copyright file="PreservationItemReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DocumentTrust;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Reads the preserved copy of a document from the vault and compares it with the sealed hash.</summary>
/// <param name="vault">The vault.</param>
/// <param name="tenant">The company.</param>
public sealed class PreservationItemReader(IDmsVault vault, ITenantProvider tenant)
{
    /// <summary>Reads the file of a document.</summary>
    /// <param name="item">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or why it is not intact.</returns>
    public Task<PreservationItemFile> ReadAsync(PreservationItem item, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return ReadCoreAsync(item, cancellationToken);
    }

    private async Task<PreservationItemFile> ReadCoreAsync(PreservationItem item, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? throw new InvalidOperationException("The preservation archive needs a tenant.");
        var content = await vault.ReadAsync(tenantId, item.StoragePath, cancellationToken).ConfigureAwait(false);
        if (content is null)
        {
            return new PreservationItemFile(default, PreservationFailureReasons.Missing);
        }

        var matches = string.Equals(Convert.ToHexStringLower(SHA256.HashData(content)), item.Sha256, StringComparison.OrdinalIgnoreCase);
        return matches ? new PreservationItemFile(content, Failure: null) : new PreservationItemFile(default, PreservationFailureReasons.HashMismatch);
    }
}
