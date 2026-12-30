// <copyright file="VaultAndAssetStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Infrastructure.DocumentManagement;
using FatturaFacile.Infrastructure.PrintDesigner;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Storage;

/// <summary>The encrypted vault of the document manager and the store of the letterhead pictures.</summary>
public sealed class VaultAndAssetStoreTests : IDisposable
{
    private static readonly byte[] Content = [10, 20, 30, 40];
    private static readonly Guid Tenant = Guid.CreateVersion7();

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ff-vault-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Vault_EncryptsPerCompany(bool configuredKey)
    {
        var key = configuredKey ? Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)) : null;
        var vault = Vault(_directory, key);

        var first = await vault.StoreAsync(Tenant, Content, default);
        var second = await vault.StoreAsync(Tenant, Content, default);
        var reopened = await Vault(_directory, key).ReadAsync(Tenant, first.StoragePath, default);

        Assert.Equal(Content, reopened);
        Assert.Equal(Content, await vault.ReadAsync(Tenant, second.StoragePath, default));
        Assert.Equal(1 + 12 + 16 + Content.Length, first.EncryptedSizeBytes);
        Assert.Equal(!configuredKey, File.Exists(Path.Combine(_directory, "vault.key")));
        _ = await Assert.ThrowsAnyAsync<CryptographicException>(() => vault.ReadAsync(Guid.NewGuid(), first.StoragePath, default));
    }

    [Fact]
    public async Task Vault_ReadsNothingThatIsMissingDeletedOrOfAnotherFormat()
    {
        var vault = Vault(_directory, masterKey: null);
        var receipt = await vault.StoreAsync(Tenant, Content, default);
        var full = Path.Combine(_directory, receipt.StoragePath);
        var bytes = await File.ReadAllBytesAsync(full);
        bytes[0] = 9;
        await File.WriteAllBytesAsync(full, bytes);
        await File.WriteAllBytesAsync(Path.Combine(_directory, "short.bin"), [1, 2]);

        _ = await Assert.ThrowsAsync<CryptographicException>(() => vault.ReadAsync(Tenant, receipt.StoragePath, default));
        _ = await Assert.ThrowsAsync<CryptographicException>(() => vault.ReadAsync(Tenant, "short.bin", default));
        await vault.DeleteAsync(receipt.StoragePath);
        await vault.DeleteAsync(receipt.StoragePath);

        Assert.Null(await vault.ReadAsync(Tenant, receipt.StoragePath, default));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => vault.ReadAsync(Tenant, "../outside.bin", default));
    }

    [Fact]
    public async Task Vault_RefusesAShortMasterKey()
    {
        var vault = Vault(_directory, Convert.ToBase64String(new byte[16]));

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => vault.StoreAsync(Tenant, Content, default));
    }

    [Fact]
    public async Task Vault_WithoutADirectoryKeepsFilesBesideTheApplication()
    {
        var vault = Vault(directory: null, Convert.ToBase64String(new byte[32]));

        var receipt = await vault.StoreAsync(Tenant, Content, default);
        var exists = File.Exists(Path.Combine(AppContext.BaseDirectory, "App_Data", "dms-vault", receipt.StoragePath));
        await vault.DeleteAsync(receipt.StoragePath);

        Assert.True(exists);
    }

    [Fact]
    public async Task Assets_AreKeptListedAndRemovedPerCompany()
    {
        var store = Assets(_directory);

        Assert.Empty(await store.ListAsync(Tenant, "logo", default));
        Assert.Null(await store.ReadAsync(Tenant, "logo/a.png", default));
        Assert.False(await store.DeleteAsync(Tenant, "logo/a.png", default));
        await store.WriteAsync(Tenant, "logo/a.png", Content, default);

        var listed = Assert.Single(await store.ListAsync(Tenant, "logo/", default));
        Assert.Equal(("logo/a.png", (long)Content.Length), (listed.Path, listed.Length));
        Assert.Equal(Content, await store.ReadAsync(Tenant, "logo/a.png", default));
        Assert.Null(await store.ReadAsync(Guid.NewGuid(), "logo/a.png", default));
        Assert.True(await store.DeleteAsync(Tenant, "logo/a.png", default));
        Assert.Null(await store.ReadAsync(Tenant, "logo/a.png", default));
    }

    [Fact]
    public async Task Assets_OutsideTheCompanyOrOverTheLimitAreNotPictures()
    {
        var store = Assets(_directory, maxBytes: 2);
        await store.WriteAsync(Tenant, "logo/big.png", Content, default);

        var refused = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => store.WriteAsync(Tenant, "../other/a.png", Content, default));

        Assert.Equal("logo_path_invalid", refused.Code);
        Assert.Null(await store.ReadAsync(Tenant, "logo/big.png", default));
        Assert.Null(await store.ReadAsync(Tenant, "../other/a.png", default));
        Assert.False(await store.DeleteAsync(Tenant, "../other/a.png", default));
        Assert.Empty(await store.ListAsync(Tenant, "..", default));
    }

    [Fact]
    public async Task Assets_WithoutADirectoryKeepPicturesBesideTheApplication()
    {
        var store = Assets(directory: null);
        var tenant = Guid.NewGuid();

        await store.WriteAsync(tenant, "logo/a.png", Content, default);
        var exists = File.Exists(Path.Combine(AppContext.BaseDirectory, "App_Data", "print-assets", tenant.ToString("D"), "logo", "a.png"));
        var removed = await store.DeleteAsync(tenant, "logo/a.png", default);

        Assert.True(exists);
        Assert.True(removed);
    }

    private static FileSystemDmsVault Vault(string? directory, string? masterKey) =>
        new(Options.Create(new DmsVaultOptions { Directory = directory, MasterKey = masterKey }));

    private static FileSystemPrintAssetStore Assets(string? directory, int? maxBytes = null)
    {
        var options = new PrintAssetStorageOptions { Directory = directory };
        if (maxBytes is { } limit)
        {
            options.MaxBytes = limit;
        }

        return new(Options.Create(options));
    }
}
