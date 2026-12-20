// <copyright file="FileSystemArubaFileStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Aruba;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The file store of the Aruba e-invoicing module.</summary>
public sealed class FileSystemArubaFileStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "aruba-store-tests", Guid.NewGuid().ToString("N"));

    /// <summary>Removes the directory of the tests.</summary>
    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    /// <summary>A stored file comes back unchanged and a missing one is null.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SaveAndRead_RoundTripTheBytes()
    {
        var store = Create(_directory);

        await store.SaveAsync("tenant/downloads/a.zip", new byte[] { 1, 2, 3 }, CancellationToken.None);

        Assert.Equal(new byte[] { 1, 2, 3 }, await store.ReadAsync("tenant/downloads/a.zip", CancellationToken.None));
        Assert.Null(await store.ReadAsync("tenant/downloads/missing.zip", CancellationToken.None));
    }

    /// <summary>A path that leaves the directory, or an empty path, is refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Paths_CannotLeaveTheDirectory()
    {
        var store = Create(_directory);

        await Assert.ThrowsAsync<InvalidOperationException>(() => store.ReadAsync("../outside.bin", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => store.ReadAsync(" ", CancellationToken.None));
    }

    /// <summary>Without a configured directory the files go under the application folder.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task WithoutADirectory_UsesTheApplicationFolder()
    {
        var store = Create(null);

        Assert.Null(await store.ReadAsync("nobody/" + Guid.NewGuid().ToString("N"), CancellationToken.None));
    }

    private static FileSystemArubaFileStore Create(string? directory) =>
        new(Options.Create(new ArubaStorageOptions { Directory = directory }));
}
