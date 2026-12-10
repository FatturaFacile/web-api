// <copyright file="FileSystemBackupFileStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.TenantBackups;
using FatturaFacile.Infrastructure.TenantBackups;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The file system store of the backup archives.
/// </summary>
public sealed class FileSystemBackupFileStoreTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-store", Guid.NewGuid().ToString("N"));

    [Fact]
    public async Task Save_Read_AndDelete_WorkOnARelativePath()
    {
        var store = Store(_root);

        await store.SaveAsync("tenant/a.zip", new byte[] { 1, 2, 3 }, CancellationToken.None);
        await store.SaveAsync("tenant/a.zip", new byte[] { 4, 5 }, CancellationToken.None);
        var read = await store.ReadAsync("tenant/a.zip", CancellationToken.None);
        await store.DeleteAsync("tenant/a.zip", CancellationToken.None);
        await store.DeleteAsync("tenant/a.zip", CancellationToken.None);

        Assert.Equal(new byte[] { 4, 5 }, read);
        Assert.Null(await store.ReadAsync("tenant/a.zip", CancellationToken.None));
        Assert.Null(await store.ReadAsync("tenant/never.zip", CancellationToken.None));
    }

    [Fact]
    public async Task ThePathCannotLeaveTheDirectory()
    {
        var store = Store(_root);

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.ReadAsync("../outside.zip", CancellationToken.None));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.SaveAsync("../../outside.zip", new byte[] { 1 }, CancellationToken.None));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.DeleteAsync("../outside.zip", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentException>(() => store.ReadAsync(" ", CancellationToken.None));
    }

    [Fact]
    public async Task WithoutADirectory_TheArchivesGoUnderTheApplicationDirectory()
    {
        var store = Store(null);
        var path = $"{Guid.NewGuid():N}/default.zip";

        await store.SaveAsync(path, "x"u8.ToArray(), CancellationToken.None);

        Assert.True(File.Exists(Path.Combine(AppContext.BaseDirectory, "App_Data", "backups", path)));
        await store.DeleteAsync(path, CancellationToken.None);
    }

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    private static FileSystemBackupFileStore Store(string? directory) => new(Options.Create(new BackupOptions { Directory = directory }));
}
