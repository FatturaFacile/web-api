// <copyright file="IDmsVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The encrypted vault that keeps the files of the document manager.</summary>
public interface IDmsVault
{
    /// <summary>Encrypts and stores a file.</summary>
    /// <param name="tenantId">The company that owns the file; each company has its own key.</param>
    /// <param name="content">The plain content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Where and how the file was stored.</returns>
    public Task<DmsVaultReceipt> StoreAsync(Guid tenantId, ReadOnlyMemory<byte> content, CancellationToken cancellationToken);

    /// <summary>Reads and decrypts a file.</summary>
    /// <param name="tenantId">The company that owns the file.</param>
    /// <param name="storagePath">The path returned when the file was stored.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plain content, or <see langword="null"/> when the file does not exist.</returns>
    /// <exception cref="System.Security.Cryptography.CryptographicException">The file was altered or belongs to another company.</exception>
    public Task<byte[]?> ReadAsync(Guid tenantId, string storagePath, CancellationToken cancellationToken);

    /// <summary>Removes a file, if it exists.</summary>
    /// <param name="storagePath">The path returned when the file was stored.</param>
    /// <returns>A task.</returns>
    public Task DeleteAsync(string storagePath);
}
