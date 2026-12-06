// <copyright file="FileSystemRfqFileStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Procurement;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class FileSystemRfqFileStoreTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "fatturafacile-rfq-tests-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Fact]
    public async Task SaveAsync_WritesTheFileAndCreatesItsDirectories()
    {
        byte[] content = [1, 2, 3];

        await Store().SaveAsync("rfq-attachments/tenant/rfq/file.bin", content, CancellationToken.None);

        var path = Path.Combine(_root, "rfq-attachments", "tenant", "rfq", "file.bin");
        Assert.True(File.Exists(path));
        Assert.Equal(content, await File.ReadAllBytesAsync(path));
    }

    [Fact]
    public async Task SaveAsync_ReplacesAnExistingFile()
    {
        await Store().SaveAsync("a/file.bin", [1, 2, 3], CancellationToken.None);

        await Store().SaveAsync("a/file.bin", [9], CancellationToken.None);

        Assert.Equal([9], await Store().ReadAsync("a/file.bin", CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_ReturnsWhatWasSaved()
    {
        await Store().SaveAsync("a/b/file.bin", [4, 5, 6], CancellationToken.None);

        Assert.Equal([4, 5, 6], await Store().ReadAsync("a/b/file.bin", CancellationToken.None));
    }

    [Fact]
    public async Task ReadAsync_ReturnsNothingForAFileThatDoesNotExist() =>
        Assert.Null(await Store().ReadAsync("missing/file.bin", CancellationToken.None));

    [Fact]
    public async Task DeleteAsync_RemovesTheFile()
    {
        await Store().SaveAsync("a/file.bin", [1], CancellationToken.None);

        await Store().DeleteAsync("a/file.bin", CancellationToken.None);

        Assert.Null(await Store().ReadAsync("a/file.bin", CancellationToken.None));
    }

    [Fact]
    public async Task DeleteAsync_IgnoresAFileThatIsAlreadyGone()
    {
        await Store().DeleteAsync("missing/file.bin", CancellationToken.None);

        Assert.False(File.Exists(Path.Combine(_root, "missing", "file.bin")));
    }

    [Theory]
    [InlineData("../outside.bin")]
    [InlineData("a/../../outside.bin")]
    [InlineData("..")]
    [InlineData(".")]
    public async Task EveryOperationRefusesAPathThatLeavesTheStorageDirectory(string path)
    {
        var store = Store();

        await Assert.ThrowsAsync<InvalidOperationException>(() => store.SaveAsync(path, [1], CancellationToken.None));
        await Assert.ThrowsAsync<InvalidOperationException>(() => store.ReadAsync(path, CancellationToken.None));
        await Assert.ThrowsAsync<InvalidOperationException>(() => store.DeleteAsync(path, CancellationToken.None));
    }

    [Fact]
    public async Task EveryOperationRefusesAnAbsolutePathOutsideTheStorageDirectory()
    {
        var outside = Path.Combine(Path.GetTempPath(), "fatturafacile-outside-" + Guid.NewGuid().ToString("N") + ".bin");
        var store = Store();

        await Assert.ThrowsAsync<InvalidOperationException>(() => store.SaveAsync(outside, [1], CancellationToken.None));

        Assert.False(File.Exists(outside));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task EveryOperationRefusesABlankPath(string? path)
    {
        var store = Store();

        await Assert.ThrowsAnyAsync<ArgumentException>(() => store.SaveAsync(path!, [1], CancellationToken.None));
        await Assert.ThrowsAnyAsync<ArgumentException>(() => store.ReadAsync(path!, CancellationToken.None));
        await Assert.ThrowsAnyAsync<ArgumentException>(() => store.DeleteAsync(path!, CancellationToken.None));
    }

    [Fact]
    public Task SaveAsync_RejectsMissingContent() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Store().SaveAsync("a/file.bin", null!, CancellationToken.None));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task TheStorageDirectoryDefaultsToAppDataRfqUnderTheApplicationDirectory(string? configured)
    {
        var store = new FileSystemRfqFileStore(Options.Create(new RfqStorageOptions { Directory = configured }));
        var folder = "default-test-" + Guid.NewGuid().ToString("N");
        var path = Path.Combine(AppContext.BaseDirectory, "App_Data", "rfq", folder);
        try
        {
            await store.SaveAsync(folder + "/file.bin", [7], CancellationToken.None);

            Assert.True(File.Exists(Path.Combine(path, "file.bin")));
            Assert.Equal([7], await store.ReadAsync(folder + "/file.bin", CancellationToken.None));
            await store.DeleteAsync(folder + "/file.bin", CancellationToken.None);
            Assert.False(File.Exists(Path.Combine(path, "file.bin")));
        }
        finally
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
    }

    private FileSystemRfqFileStore Store() => new(Options.Create(new RfqStorageOptions { Directory = _root }));
}
