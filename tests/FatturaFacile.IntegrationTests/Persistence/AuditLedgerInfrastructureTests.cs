// <copyright file="AuditLedgerInfrastructureTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Infrastructure.AuditLedger;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class AuditLedgerInfrastructureTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "fatturafacile-audit-store-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public async Task Store_SavesAndReadsAPackage()
    {
        var store = Store();

        await store.SaveAsync("tenant/export.zip", [1, 2, 3], CancellationToken.None);

        Assert.Equal([1, 2, 3], await store.ReadAsync("tenant/export.zip", CancellationToken.None));
        Assert.Null(await store.ReadAsync("tenant/other.zip", CancellationToken.None));
    }

    [Fact]
    public async Task Store_RefusesAPathThatLeavesTheDirectory()
    {
        var store = Store();

        await Assert.ThrowsAsync<InvalidOperationException>(() => store.SaveAsync("../escape.zip", [1], CancellationToken.None));
        await Assert.ThrowsAsync<InvalidOperationException>(() => store.ReadAsync("..\\..\\escape.zip", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => store.ReadAsync(" ", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => store.SaveAsync("a.zip", null!, CancellationToken.None));
    }

    [Fact]
    public async Task Store_UsesTheDefaultDirectoryNextToTheApplicationWhenNoneIsConfigured()
    {
        var store = new FileSystemAuditPackageStore(Options.Create(new AuditStorageOptions()));
        var name = "default-" + Guid.NewGuid().ToString("N") + ".zip";
        var path = Path.Combine(AppContext.BaseDirectory, "App_Data", "audit", name);

        try
        {
            await store.SaveAsync(name, [9], CancellationToken.None);

            Assert.True(File.Exists(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Registration_BindsTheSettingsAndRegistersTheStore()
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>(StringComparer.Ordinal)
            {
                ["AuditLedger:ActiveKeyVersion"] = "2",
                ["AuditLedger:MasterKeys:2"] = "secret",
                ["AuditStorage:Directory"] = _directory,
            })
            .Build();
        var services = new ServiceCollection();

        _ = services.AddAuditLedgerInfrastructure(configuration);
        using var provider = services.BuildServiceProvider();

        var ledger = provider.GetRequiredService<IOptions<AuditLedgerOptions>>().Value;
        Assert.Equal(2, ledger.ActiveKeyVersion);
        Assert.Equal("secret", ledger.MasterKeys["2"]);
        Assert.Equal(_directory, provider.GetRequiredService<IOptions<AuditStorageOptions>>().Value.Directory);
        Assert.IsType<FileSystemAuditPackageStore>(provider.GetRequiredService<IAuditPackageStore>());
        Assert.Throws<ArgumentNullException>(() => AuditLedgerInfrastructureRegistration.AddAuditLedgerInfrastructure(null!, configuration));
        Assert.Throws<ArgumentNullException>(() => services.AddAuditLedgerInfrastructure(null!));
    }

    private FileSystemAuditPackageStore Store() => new(Options.Create(new AuditStorageOptions { Directory = _directory }));
}
