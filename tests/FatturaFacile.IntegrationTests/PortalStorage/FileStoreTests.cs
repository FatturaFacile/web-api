// <copyright file="FileStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Privacy.Governance;
using FatturaFacile.Infrastructure.Aruba;
using FatturaFacile.Infrastructure.Portal;
using FatturaFacile.Infrastructure.Privacy;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.PortalStorage;

/// <summary>
/// The file stores of the portal attachments, the privacy artifacts and the Aruba files stay inside their directory.
/// </summary>
public sealed class FileStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ff-stores-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public async Task PortalAttachments_AreSavedAndReadInsideTheDirectory()
    {
        var store = Portal(_directory);

        await store.SaveAsync("tenant/file.bin", new byte[] { 1, 2 }, default);

        Assert.Equal([1, 2], await store.ReadAsync("tenant/file.bin", default));
        Assert.Null(await store.ReadAsync("tenant/missing.bin", default));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.ReadAsync("../outside.bin", default));
        _ = await Assert.ThrowsAsync<ArgumentException>(() => store.SaveAsync(" ", new byte[] { 1 }, default));
    }

    [Fact]
    public async Task PrivacyArtifacts_AreSavedAndReadInsideTheDirectory()
    {
        var store = Privacy(_directory);

        await store.SaveAsync("tenant/export.zip", [3], default);

        Assert.Equal([3], await store.ReadAsync("tenant/export.zip", default));
        Assert.Null(await store.ReadAsync("tenant/missing.zip", default));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.ReadAsync("../outside.zip", default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => store.SaveAsync("a", null!, default));
    }

    [Fact]
    public async Task ArubaFiles_AreSavedAndReadInsideTheDirectory()
    {
        var store = Aruba(_directory);

        await store.SaveAsync("tenant/invoice.xml", new byte[] { 4 }, default);

        Assert.Equal([4], await store.ReadAsync("tenant/invoice.xml", default));
        Assert.Null(await store.ReadAsync("tenant/missing.xml", default));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.ReadAsync("../outside.xml", default));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(" ")]
    public async Task WithoutAConfiguredDirectory_TheDefaultOneIsRead(string? configured)
    {
        var missing = "missing-" + Guid.NewGuid().ToString("N");

        Assert.Null(await Portal(configured).ReadAsync(missing, default));
        Assert.Null(await Privacy(configured).ReadAsync(missing, default));
        Assert.Null(await Aruba(configured).ReadAsync(missing, default));
    }

    private static FileSystemPortalAttachmentStore Portal(string? directory) =>
        new(Options.Create(new PortalAttachmentStorageOptions { Directory = directory }));

    private static FileSystemPrivacyArtifactStore Privacy(string? directory) =>
        new(Options.Create(new PrivacyGovernanceOptions { ArtifactDirectory = directory }));

    private static FileSystemArubaFileStore Aruba(string? directory) =>
        new(Options.Create(new ArubaStorageOptions { Directory = directory }));
}
