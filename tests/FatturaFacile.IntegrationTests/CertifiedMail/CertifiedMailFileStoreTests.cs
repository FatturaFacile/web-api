// <copyright file="CertifiedMailFileStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.CertifiedMail;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.CertifiedMail;

/// <summary>
/// The directory of the preserved envelopes: round trip, missing files, the default root and escaping paths.
/// </summary>
public sealed class CertifiedMailFileStoreTests
{
    [Fact]
    public async Task Envelopes_AreSavedAndReadBelowTheConfiguredDirectory()
    {
        var root = Path.Combine(Path.GetTempPath(), "ff-mail-" + Guid.NewGuid().ToString("N"));
        var store = Store(root);
        try
        {
            await store.SaveAsync("tenant/message.eml", new byte[] { 1, 2 }, default);

            Assert.Equal([1, 2], await store.ReadAsync("tenant/message.eml", default));
            Assert.Null(await store.ReadAsync("tenant/missing.eml", default));
            Assert.True(File.Exists(Path.Combine(root, "tenant", "message.eml")));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    public async Task WithoutADirectory_TheDataFolderOfTheApplicationIsUsed(string configured)
    {
        var name = Guid.NewGuid().ToString("N") + ".eml";
        var expected = Path.Combine(AppContext.BaseDirectory, "App_Data", "certified-mail", name);
        try
        {
            await Store(configured).SaveAsync(name, new byte[] { 3 }, default);

            Assert.True(File.Exists(expected));
        }
        finally
        {
            File.Delete(expected);
        }
    }

    [Fact]
    public async Task PathsOutsideTheDirectory_AreRefused()
    {
        var store = Store(Path.Combine(Path.GetTempPath(), "ff-mail-closed"));

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.ReadAsync("../outside.eml", default));
        _ = await Assert.ThrowsAsync<ArgumentException>(() => store.ReadAsync(" ", default));
    }

    private static FileSystemCertifiedMailFileStore Store(string? directory) =>
        new(Options.Create(new CertifiedMailStorageOptions { Directory = directory }));
}
