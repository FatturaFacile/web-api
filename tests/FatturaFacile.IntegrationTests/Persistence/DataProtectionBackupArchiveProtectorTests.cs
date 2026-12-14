// <copyright file="DataProtectionBackupArchiveProtectorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.TenantBackups;
using Microsoft.AspNetCore.DataProtection;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The encryption of the stored archives and the signature of their manifest.
/// </summary>
public sealed class DataProtectionBackupArchiveProtectorTests
{
    private readonly DataProtectionBackupArchiveProtector _protector = new(new EphemeralDataProtectionProvider());

    [Fact]
    public void Encrypt_HidesTheContent_AndDecryptGivesItBack()
    {
        var plain = "PK secret archive"u8.ToArray();

        var encrypted = _protector.Encrypt(plain);

        Assert.True(_protector.IsEncrypted(encrypted));
        Assert.False(_protector.IsEncrypted(plain));
        Assert.Equal(-1, encrypted.AsSpan().IndexOf("secret archive"u8));
        Assert.Equal(plain, _protector.Decrypt(encrypted));
    }

    [Fact]
    public void Decrypt_RefusesPlainAlteredAndForeignContent()
    {
        var encrypted = _protector.Encrypt("content"u8);
        var altered = (byte[])encrypted.Clone();
        altered[^1] ^= 0xFF;
        var foreign = new DataProtectionBackupArchiveProtector(new EphemeralDataProtectionProvider()).Encrypt("content"u8);

        Assert.Null(_protector.Decrypt("PK plain"u8));
        Assert.Null(_protector.Decrypt(altered));
        Assert.Null(_protector.Decrypt(foreign));
    }

    [Fact]
    public void Sign_ProvesThatThisServerSignedThisManifest()
    {
        var signature = _protector.Sign(/*lang=json,strict*/ "{\"a\":1}");

        Assert.True(_protector.Verify(/*lang=json,strict*/ "{\"a\":1}", signature));
        Assert.True(_protector.Verify(/*lang=json,strict*/ "{\"a\":1}", signature + "\n"));
        Assert.False(_protector.Verify(/*lang=json,strict*/ "{\"a\":2}", signature));
        Assert.False(_protector.Verify(/*lang=json,strict*/ "{\"a\":1}", "garbage"));
        Assert.False(_protector.Verify(/*lang=json,strict*/ "{\"a\":1}", string.Empty));
        Assert.False(new DataProtectionBackupArchiveProtector(new EphemeralDataProtectionProvider()).Verify(/*lang=json,strict*/ "{\"a\":1}", signature));
    }

    [Fact]
    public void TheMethods_RefuseNullArguments()
    {
        _ = Assert.Throws<ArgumentNullException>(() => new DataProtectionBackupArchiveProtector(null!));
        _ = Assert.Throws<ArgumentNullException>(() => _protector.Sign(null!));
        _ = Assert.Throws<ArgumentNullException>(() => _protector.Verify(null!, "x"));
        _ = Assert.Throws<ArgumentNullException>(() => _protector.Verify("x", null!));
    }
}
