// <copyright file="FileSystemQuoteDocumentStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Infrastructure.Quoting;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Quoting;

/// <summary>
/// The file system store of the signed proposals and audit certificates.
/// </summary>
public sealed class FileSystemQuoteDocumentStoreTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "cpq-store-" + Guid.NewGuid().ToString("N"));

    [Fact]
    public async Task SaveAsync_WritesTheFile_AndReadAsyncReturnsIt()
    {
        var store = Store(_root);

        await store.SaveAsync("tenant/quote/proposal.pdf", [1, 2, 3], CancellationToken.None);

        Assert.Equal(new byte[] { 1, 2, 3 }, await store.ReadAsync("tenant/quote/proposal.pdf", CancellationToken.None));
        Assert.True(File.Exists(Path.Combine(_root, "tenant", "quote", "proposal.pdf")));
    }

    [Fact]
    public async Task ReadAsync_MissingFile_ReturnsNull() =>
        Assert.Null(await Store(_root).ReadAsync("nothing/here.pdf", CancellationToken.None));

    [Fact]
    public async Task Paths_CannotLeaveTheStorageDirectory_OrBeBlank()
    {
        var store = Store(_root);

        await Assert.ThrowsAsync<InvalidOperationException>(() => store.SaveAsync("../escape.pdf", [1], CancellationToken.None));
        await Assert.ThrowsAsync<InvalidOperationException>(() => store.ReadAsync("../../escape.pdf", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => store.ReadAsync(" ", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => store.SaveAsync("a.pdf", null!, CancellationToken.None));
    }

    [Fact]
    public async Task WithoutAConfiguredDirectory_TheStoreUsesTheApplicationFolder()
    {
        var store = Store(storageDirectory: null);
        var path = "default-" + Guid.NewGuid().ToString("N") + "/doc.pdf";

        await store.SaveAsync(path, [9], CancellationToken.None);

        var full = Path.Combine(AppContext.BaseDirectory, "App_Data", "quotes", path);
        Assert.True(File.Exists(full));
        Directory.Delete(Path.GetDirectoryName(full)!, recursive: true);
    }

    /// <inheritdoc/>
    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    private static FileSystemQuoteDocumentStore Store(string? storageDirectory) =>
        new(Options.Create(new QuotingOptions { StorageDirectory = storageDirectory }));
}
