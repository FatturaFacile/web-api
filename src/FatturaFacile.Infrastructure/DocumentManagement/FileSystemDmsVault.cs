// <copyright file="FileSystemDmsVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.DocumentManagement;
using FatturaFacile.Domain.DocumentManagement;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.DocumentManagement;

/// <summary>
/// Keeps the files of the document manager on disk, encrypted with AES-256-GCM. Each company has its own key, derived from the master key
/// with HKDF-SHA256; the company is also part of the authenticated data, so a file moved to another company does not decrypt.
/// A file is: format byte, 12-byte nonce, 16-byte tag, ciphertext.
/// </summary>
/// <param name="options">The vault settings.</param>
public sealed class FileSystemDmsVault(IOptions<DmsVaultOptions> options) : IDmsVault
{
    private const byte Format = 1;
    private const int NonceSize = 12;
    private const int TagSize = 16;
    private const int KeySize = 32;
    private const string KeyFile = "vault.key";

    private byte[]? _master;

    /// <inheritdoc/>
    public async Task<DmsVaultReceipt> StoreAsync(Guid tenantId, ReadOnlyMemory<byte> content, CancellationToken cancellationToken)
    {
        var plain = content.Span;
        var nonce = RandomNumberGenerator.GetBytes(NonceSize);
        var tag = new byte[TagSize];
        var encrypted = new byte[plain.Length];
        using (var aes = new AesGcm(TenantKey(tenantId), TagSize))
        {
            aes.Encrypt(nonce, plain, encrypted, tag, tenantId.ToByteArray());
        }

        var file = new byte[1 + NonceSize + TagSize + encrypted.Length];
        file[0] = Format;
        nonce.CopyTo(file, 1);
        tag.CopyTo(file, 1 + NonceSize);
        encrypted.CopyTo(file, 1 + NonceSize + TagSize);
        var path = string.Create(CultureInfo.InvariantCulture, $"{tenantId:N}/{DateTime.UtcNow:yyyy}/{Guid.CreateVersion7():N}.bin");
        var full = Resolve(path);
        _ = Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        await File.WriteAllBytesAsync(full, file, cancellationToken).ConfigureAwait(false);
        return new DmsVaultReceipt(path, file.Length, DmsBlob.AesGcm, 1);
    }

    /// <inheritdoc/>
    public async Task<byte[]?> ReadAsync(Guid tenantId, string storagePath, CancellationToken cancellationToken)
    {
        var full = Resolve(storagePath);
        if (!File.Exists(full))
        {
            return null;
        }

        var file = await File.ReadAllBytesAsync(full, cancellationToken).ConfigureAwait(false);
        if (file.Length < 1 + NonceSize + TagSize || file[0] != Format)
        {
            throw new CryptographicException("The vault file is not in a known format.");
        }

        var plain = new byte[file.Length - 1 - NonceSize - TagSize];
        using var aes = new AesGcm(TenantKey(tenantId), TagSize);
        aes.Decrypt(
            file.AsSpan(1, NonceSize),
            file.AsSpan(1 + NonceSize + TagSize),
            file.AsSpan(1 + NonceSize, TagSize),
            plain,
            tenantId.ToByteArray());
        return plain;
    }

    /// <inheritdoc/>
    public Task DeleteAsync(string storagePath)
    {
        var full = Resolve(storagePath);
        if (File.Exists(full))
        {
            File.Delete(full);
        }

        return Task.CompletedTask;
    }

    private string Root()
    {
        var configured = options.Value.Directory;
        return Path.GetFullPath(string.IsNullOrWhiteSpace(configured) ? Path.Combine(AppContext.BaseDirectory, "App_Data", "dms-vault") : configured);
    }

    private string Resolve(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var root = Root();
        var full = Path.GetFullPath(Path.Combine(root, path));
        return full.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal)
            ? full
            : throw new InvalidOperationException("The file path leaves the vault directory.");
    }

    private byte[] TenantKey(Guid tenantId) =>
        HKDF.DeriveKey(HashAlgorithmName.SHA256, Master(), KeySize, salt: tenantId.ToByteArray(), info: "dms-vault-v1"u8.ToArray());

    private byte[] Master()
    {
        if (_master is not null)
        {
            return _master;
        }

        if (!string.IsNullOrWhiteSpace(options.Value.MasterKey))
        {
            var configured = Convert.FromBase64String(options.Value.MasterKey);
            if (configured.Length != KeySize)
            {
                throw new InvalidOperationException("The document vault master key must be 32 bytes in base64.");
            }

            _master = configured;
            return _master;
        }

        var root = Root();
        _ = Directory.CreateDirectory(root);
        var path = Path.Combine(root, KeyFile);
        if (!File.Exists(path))
        {
            try
            {
                using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                stream.Write(RandomNumberGenerator.GetBytes(KeySize));
            }
            catch (IOException) when (File.Exists(path))
            {
                // Another request created the key first: read it below.
            }
        }

        _master = File.ReadAllBytes(path);
        return _master;
    }
}
