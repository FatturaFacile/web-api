// <copyright file="IBackupArchiveProtector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Encrypts the stored archives and signs their manifest with a key only this server holds (Laravel "BackupArchiveEncryptor" and
/// "BackupArchiveSigner").
/// </summary>
public interface IBackupArchiveProtector
{
    /// <summary>Determines whether the bytes are an archive encrypted by <see cref="Encrypt"/>.</summary>
    /// <param name="content">The content.</param>
    /// <returns><see langword="true"/> when the content is encrypted.</returns>
    public bool IsEncrypted(ReadOnlySpan<byte> content);

    /// <summary>Encrypts an archive.</summary>
    /// <param name="plain">The plain archive.</param>
    /// <returns>The encrypted archive.</returns>
    public byte[] Encrypt(ReadOnlySpan<byte> plain);

    /// <summary>Decrypts an archive.</summary>
    /// <param name="encrypted">The encrypted archive.</param>
    /// <returns>The plain archive, or <see langword="null"/> when it cannot be decrypted (altered or from another server).</returns>
    public byte[]? Decrypt(ReadOnlySpan<byte> encrypted);

    /// <summary>Signs the manifest of an archive.</summary>
    /// <param name="manifest">The manifest text.</param>
    /// <returns>The signature.</returns>
    public string Sign(string manifest);

    /// <summary>Verifies the signature of a manifest.</summary>
    /// <param name="manifest">The manifest text.</param>
    /// <param name="signature">The signature.</param>
    /// <returns><see langword="true"/> when this server signed exactly this manifest.</returns>
    public bool Verify(string manifest, string signature);
}
