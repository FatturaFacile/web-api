// <copyright file="FileSystemDmsVaultTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Infrastructure.DocumentManagement;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The encrypted vault of the document manager.</summary>
public sealed class FileSystemDmsVaultTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "dms-vault-tests", Guid.NewGuid().ToString("N"));

    /// <summary>Removes the vault directory.</summary>
    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    /// <summary>A stored file comes back unchanged, and what is on disk is not the plain content.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_EncryptsAndReadDecrypts()
    {
        var vault = Create();
        var tenant = Guid.NewGuid();
        var content = "%PDF-1.4 a secret contract"u8.ToArray();

        var receipt = await vault.StoreAsync(tenant, content, CancellationToken.None);
        var onDisk = await File.ReadAllBytesAsync(Path.Combine(_directory, receipt.StoragePath));
        var read = await vault.ReadAsync(tenant, receipt.StoragePath, CancellationToken.None);

        Assert.Equal(content, read);
        Assert.Equal(DmsBlob.AesGcm, receipt.Algorithm);
        Assert.Equal(1, receipt.KeyVersion);
        Assert.Equal(onDisk.Length, receipt.EncryptedSizeBytes);
        Assert.Equal(content.Length + 29, onDisk.Length);
        Assert.StartsWith(tenant.ToString("N"), receipt.StoragePath, StringComparison.Ordinal);
        Assert.False(onDisk.AsSpan().IndexOf(content.AsSpan(0, 12)) >= 0);
    }

    /// <summary>The same content is encrypted differently each time.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_UsesAFreshNonce()
    {
        var vault = Create();
        var tenant = Guid.NewGuid();

        var first = await vault.StoreAsync(tenant, new byte[] { 1, 2, 3 }, CancellationToken.None);
        var second = await vault.StoreAsync(tenant, new byte[] { 1, 2, 3 }, CancellationToken.None);

        Assert.NotEqual(first.StoragePath, second.StoragePath);
        Assert.NotEqual(
            await File.ReadAllBytesAsync(Path.Combine(_directory, first.StoragePath)),
            await File.ReadAllBytesAsync(Path.Combine(_directory, second.StoragePath)));
    }

    /// <summary>An empty file can be stored.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Store_AcceptsAnEmptyFile()
    {
        var vault = Create();
        var tenant = Guid.NewGuid();

        var receipt = await vault.StoreAsync(tenant, ReadOnlyMemory<byte>.Empty, CancellationToken.None);

        Assert.Empty((await vault.ReadAsync(tenant, receipt.StoragePath, CancellationToken.None))!);
    }

    /// <summary>A file read by another company, or altered on disk, does not decrypt.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Read_RefusesOtherCompaniesAndAlteredFiles()
    {
        var vault = Create();
        var tenant = Guid.NewGuid();
        var receipt = await vault.StoreAsync(tenant, new byte[] { 9, 8, 7, 6 }, CancellationToken.None);
        var path = Path.Combine(_directory, receipt.StoragePath);

        _ = await Assert.ThrowsAnyAsync<CryptographicException>(() => vault.ReadAsync(Guid.NewGuid(), receipt.StoragePath, CancellationToken.None));
        var bytes = await File.ReadAllBytesAsync(path);
        bytes[^1] ^= 0xFF;
        await File.WriteAllBytesAsync(path, bytes);
        _ = await Assert.ThrowsAnyAsync<CryptographicException>(() => vault.ReadAsync(tenant, receipt.StoragePath, CancellationToken.None));
        await File.WriteAllBytesAsync(path, [2, 1, 2]);
        _ = await Assert.ThrowsAnyAsync<CryptographicException>(() => vault.ReadAsync(tenant, receipt.StoragePath, CancellationToken.None));
        await File.WriteAllBytesAsync(path, new byte[40]);
        _ = await Assert.ThrowsAnyAsync<CryptographicException>(() => vault.ReadAsync(tenant, receipt.StoragePath, CancellationToken.None));
    }

    /// <summary>A missing file reads as nothing, and delete is safe to repeat.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ReadAndDelete_HandleMissingFiles()
    {
        var vault = Create();
        var tenant = Guid.NewGuid();
        var receipt = await vault.StoreAsync(tenant, new byte[] { 1 }, CancellationToken.None);

        await vault.DeleteAsync(receipt.StoragePath);
        await vault.DeleteAsync(receipt.StoragePath);

        Assert.Null(await vault.ReadAsync(tenant, receipt.StoragePath, CancellationToken.None));
        Assert.False(File.Exists(Path.Combine(_directory, receipt.StoragePath)));
    }

    /// <summary>A path that leaves the vault directory is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Paths_CannotLeaveTheVault()
    {
        var vault = Create();

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => vault.ReadAsync(Guid.NewGuid(), "../outside.bin", CancellationToken.None));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => vault.DeleteAsync("../../outside.bin"));
        _ = await Assert.ThrowsAsync<ArgumentException>(() => vault.DeleteAsync(" "));
    }

    /// <summary>Without a configured key the vault creates its own once and keeps using it.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MasterKey_IsCreatedOnceAndReused()
    {
        var tenant = Guid.NewGuid();
        var receipt = await Create().StoreAsync(tenant, new byte[] { 5, 5 }, CancellationToken.None);
        var key = await File.ReadAllBytesAsync(Path.Combine(_directory, "vault.key"));

        var read = await Create().ReadAsync(tenant, receipt.StoragePath, CancellationToken.None);

        Assert.Equal(32, key.Length);
        Assert.Equal(new byte[] { 5, 5 }, read);
    }

    /// <summary>A configured master key is used as given; one of the wrong size is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task MasterKey_CanBeConfigured()
    {
        var tenant = Guid.NewGuid();
        var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        var configured = Create(key);
        var receipt = await configured.StoreAsync(tenant, new byte[] { 7 }, CancellationToken.None);

        var sameKey = await Create(key).ReadAsync(tenant, receipt.StoragePath, CancellationToken.None);
        _ = await Assert.ThrowsAnyAsync<CryptographicException>(() => Create(Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))).ReadAsync(tenant, receipt.StoragePath, CancellationToken.None));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => Create(Convert.ToBase64String(new byte[16])).StoreAsync(tenant, new byte[] { 1 }, CancellationToken.None));

        Assert.Equal(new byte[] { 7 }, sameKey);
        Assert.False(File.Exists(Path.Combine(_directory, "vault.key")));
    }

    /// <summary>Without a directory the vault lives next to the application.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Directory_DefaultsNextToTheApplication()
    {
        var vault = new FileSystemDmsVault(Options.Create(new DmsVaultOptions { MasterKey = Convert.ToBase64String(new byte[32]) }));

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => vault.DeleteAsync("../escape.bin"));
        Assert.Equal("DocumentVault", DmsVaultOptions.SectionName);
    }

    private FileSystemDmsVault Create(string? masterKey = null) =>
        new(Options.Create(new DmsVaultOptions { Directory = _directory, MasterKey = masterKey }));
}
