// <copyright file="DataProtectionBackupArchiveProtector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.TenantBackups;
using Microsoft.AspNetCore.DataProtection;

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// Encrypts the archives and signs their manifest with ASP.NET Core Data Protection under dedicated purposes: the output is
/// authenticated, so an archive that was altered or that another server made cannot be opened or verified.
/// </summary>
public sealed class DataProtectionBackupArchiveProtector : IBackupArchiveProtector
{
    /// <summary>The Data Protection purpose of the encrypted archives.</summary>
    public const string ArchivePurpose = "FatturaFacile.Backups.Archive.v1";

    /// <summary>The Data Protection purpose of the manifest signatures.</summary>
    public const string SignaturePurpose = "FatturaFacile.Backups.Signature.v1";

    private static readonly byte[] Magic = "FFBK1\n"u8.ToArray();

    private readonly IDataProtector _archive;
    private readonly IDataProtector _signature;

    /// <summary>Initializes a new instance of the <see cref="DataProtectionBackupArchiveProtector"/> class.</summary>
    /// <param name="provider">The Data Protection provider.</param>
    public DataProtectionBackupArchiveProtector(IDataProtectionProvider provider)
    {
        ArgumentNullException.ThrowIfNull(provider);
        _archive = provider.CreateProtector(ArchivePurpose);
        _signature = provider.CreateProtector(SignaturePurpose);
    }

    /// <inheritdoc/>
    public bool IsEncrypted(ReadOnlySpan<byte> content) => content.StartsWith(Magic);

    /// <inheritdoc/>
    public byte[] Encrypt(ReadOnlySpan<byte> plain)
    {
        var protectedBytes = _archive.Protect(plain.ToArray());
        var output = new byte[Magic.Length + protectedBytes.Length];
        Magic.CopyTo(output, 0);
        protectedBytes.CopyTo(output, Magic.Length);
        return output;
    }

    /// <inheritdoc/>
    public byte[]? Decrypt(ReadOnlySpan<byte> encrypted)
    {
        if (!IsEncrypted(encrypted))
        {
            return null;
        }

        try
        {
            return _archive.Unprotect(encrypted[Magic.Length..].ToArray());
        }
        catch (Exception exception) when (exception is CryptographicException or ArgumentException or FormatException)
        {
            return null;
        }
    }

    /// <inheritdoc/>
    public string Sign(string manifest)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        return _signature.Protect(Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(manifest))));
    }

    /// <inheritdoc/>
    public bool Verify(string manifest, string signature)
    {
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentNullException.ThrowIfNull(signature);
        try
        {
            var expected = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(manifest)));
            var actual = _signature.Unprotect(signature.Trim());
            return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(expected), Encoding.UTF8.GetBytes(actual));
        }
        catch (Exception exception) when (exception is CryptographicException or ArgumentException or FormatException)
        {
            return false;
        }
    }
}
