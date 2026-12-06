// <copyright file="RfqFileStorageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RfqFileStorageTests
{
    private readonly InMemoryRfqFileStore _store = new();

    [Theory]
    [InlineData("report final.pdf", "report_final.pdf")]
    [InlineData("../../etc/passwd", "passwd")]
    [InlineData(@"C:\docs\quote v2.xlsx", "quote_v2.xlsx")]
    [InlineData("caf\u00e9.txt", "caf_.txt")]
    [InlineData("", "attachment.bin")]
    [InlineData(null, "attachment.bin")]
    [InlineData("dir/", "attachment.bin")]
    public void Sanitize_KeepsOnlySafeCharactersOfTheBaseName(string? input, string expected) =>
        Assert.Equal(expected, RfqFileStorage.Sanitize(input));

    [Fact]
    public void Sanitize_TruncatesLongNames() =>
        Assert.Equal(200, RfqFileStorage.Sanitize(new string('a', 500)).Length);

    [Fact]
    public void DirectoryOf_BuildsTheAttachmentAndTheBidPaths()
    {
        var tenant = Guid.NewGuid();
        var rfq = Guid.NewGuid();
        var bid = Guid.NewGuid();

        Assert.Equal($"rfq-attachments/{tenant}/{rfq}", RfqFileStorage.DirectoryOf(tenant, rfq));
        Assert.Equal($"rfq-bid-attachments/{tenant}/{rfq}/{bid}", RfqFileStorage.DirectoryOf(tenant, rfq, bid));
        Assert.Equal($"rfq-attachments//{rfq}", RfqFileStorage.DirectoryOf(null, rfq));
    }

    [Fact]
    public async Task SaveAsync_StoresTheBytesAndDescribesTheFile()
    {
        var storage = new RfqFileStorage(_store);

        var stored = await storage.SaveAsync("dir/", new RfqFile("my file.pdf", "application/pdf", new byte[] { 1, 2, 3 }), CancellationToken.None);

        Assert.Equal(("my_file.pdf", "application/pdf", 3L), (stored.FileName, stored.MimeType, stored.SizeBytes));
        Assert.StartsWith("dir/", stored.Path, StringComparison.Ordinal);
        Assert.EndsWith("_my_file.pdf", stored.Path, StringComparison.Ordinal);
        Assert.Equal(64, stored.Sha256.Length);
        Assert.Equal([1, 2, 3], _store.Files[stored.Path]);
    }

    [Fact]
    public async Task SaveAsync_DefaultsTheMimeType()
    {
        var storage = new RfqFileStorage(_store);

        var stored = await storage.SaveAsync("dir", new RfqFile("a.bin", " ", new byte[1]), CancellationToken.None);

        Assert.Equal("application/octet-stream", stored.MimeType);
    }

    [Fact]
    public async Task SaveAsync_RejectsABlankDirectoryAndAMissingFile()
    {
        var storage = new RfqFileStorage(_store);

        await Assert.ThrowsAsync<ArgumentException>(() => storage.SaveAsync(" ", new RfqFile("a", "b", new byte[1]), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => storage.SaveAsync("dir", null!, CancellationToken.None));
    }

    [Fact]
    public async Task LoadAsync_ReturnsTheStoredBytesAndFailsForAMissingFile()
    {
        var storage = new RfqFileStorage(_store);
        var stored = await storage.SaveAsync("dir", new RfqFile("a.txt", "text/plain", new byte[] { 1 }), CancellationToken.None);

        var loaded = await storage.LoadAsync(stored.Path, "a.txt", "text/plain", CancellationToken.None);

        Assert.Equal([1], loaded.Content.ToArray());
        await Assert.ThrowsAsync<EntityNotFoundException>(() => storage.LoadAsync("missing", "a", "b", CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => storage.LoadAsync(" ", "a", "b", CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_RemovesTheFile()
    {
        var storage = new RfqFileStorage(_store);
        var stored = await storage.SaveAsync("dir", new RfqFile("a.txt", "text/plain", new byte[] { 1 }), CancellationToken.None);

        await storage.DeleteAsync(stored.Path, CancellationToken.None);

        Assert.Empty(_store.Files);
    }
}
