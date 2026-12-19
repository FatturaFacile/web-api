// <copyright file="SignatureStorage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ElectronicSignature;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Where the documents of an envelope are kept: the original, the working copy that grows with every signature, and the signed document.</summary>
/// <param name="store">The file store.</param>
/// <param name="tenants">The current company.</param>
public sealed class SignatureStorage(ISignatureFileStore store, ITenantProvider tenants)
{
    /// <summary>Gets the directory of an envelope.</summary>
    /// <param name="envelopeId">The envelope.</param>
    /// <returns>The relative path.</returns>
    public string DirectoryOf(Guid envelopeId)
    {
        var tenantId = tenants.TenantId ?? Guid.Empty;
        return $"signatures/{tenantId:N}/{envelopeId:N}";
    }

    /// <summary>Gets the path of the PKCS#12 certificate of a provider configuration.</summary>
    /// <param name="configId">The provider configuration.</param>
    /// <returns>The relative path.</returns>
    public string CertificatePathOf(Guid configId)
    {
        var tenantId = tenants.TenantId ?? Guid.Empty;
        return $"signatures/{tenantId:N}/providers/{configId:N}/certificate.p12";
    }

    /// <summary>Saves a file.</summary>
    /// <param name="path">The relative path.</param>
    /// <param name="content">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task PutAsync(string path, ReadOnlyMemory<byte> content, CancellationToken cancellationToken) =>
        store.SaveAsync(path, content, cancellationToken);

    /// <summary>Removes a file.</summary>
    /// <param name="path">The relative path, or <see langword="null"/>.</param>
    /// <returns>A task.</returns>
    public Task DeleteAsync(string? path) => string.IsNullOrEmpty(path) ? Task.CompletedTask : store.DeleteAsync(path);

    /// <summary>Reads the original document.</summary>
    /// <param name="envelope">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The file is gone.</exception>
    public Task<byte[]> OriginalAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return GetAsync(envelope.OriginalPath, cancellationToken);
    }

    /// <summary>Reads the document the next signature applies to: the working copy once signatures were added, the original before.</summary>
    /// <param name="envelope">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The file is gone.</exception>
    public Task<byte[]> WorkingAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return GetAsync(envelope.WorkingPath ?? envelope.OriginalPath, cancellationToken);
    }

    /// <summary>Reads the signed document.</summary>
    /// <param name="envelope">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The envelope is not signed or the file is gone.</exception>
    public Task<byte[]> SignedAsync(SignatureEnvelope envelope, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(envelope);
        return GetAsync(envelope.SignedPath, cancellationToken);
    }

    private async Task<byte[]> GetAsync(string? path, CancellationToken cancellationToken)
    {
        var content = string.IsNullOrEmpty(path) ? null : await store.ReadAsync(path, cancellationToken).ConfigureAwait(false);
        return content ?? throw SignatureErrors.DocumentNotFound();
    }
}
