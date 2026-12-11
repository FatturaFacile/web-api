// <copyright file="FileSystemSafetySheetFileStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Infrastructure.Inventory;
using Microsoft.Extensions.Options;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class FileSystemSafetySheetFileStoreTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "fatturafacile-sds-tests-" + Guid.NewGuid().ToString("N"));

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

        await Store().SaveAsync("safety-data-sheets/tenant/sheet/file.pdf", content, CancellationToken.None);

        var path = Path.Combine(_root, "safety-data-sheets", "tenant", "sheet", "file.pdf");
        Assert.True(File.Exists(path));
        Assert.Equal(content, await File.ReadAllBytesAsync(path));
    }

    [Fact]
    public async Task ReadAsync_ReturnsWhatWasSaved_OrNothing()
    {
        await Store().SaveAsync("a/b/file.pdf", new byte[] { 4, 5, 6 }, CancellationToken.None);

        Assert.Equal([4, 5, 6], await Store().ReadAsync("a/b/file.pdf", CancellationToken.None));
        Assert.Null(await Store().ReadAsync("missing/file.pdf", CancellationToken.None));
    }

    [Theory]
    [InlineData("../outside.pdf")]
    [InlineData("a/../../outside.pdf")]
    [InlineData("..")]
    [InlineData(".")]
    public async Task EveryOperationRefusesAPathThatLeavesTheStorageDirectory(string path)
    {
        var store = Store();

        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.SaveAsync(path, new byte[] { 1 }, CancellationToken.None));
        _ = await Assert.ThrowsAsync<InvalidOperationException>(() => store.ReadAsync(path, CancellationToken.None));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public async Task EveryOperationRefusesABlankPath(string? path)
    {
        var store = Store();

        _ = await Assert.ThrowsAnyAsync<ArgumentException>(() => store.SaveAsync(path!, new byte[] { 1 }, CancellationToken.None));
        _ = await Assert.ThrowsAnyAsync<ArgumentException>(() => store.ReadAsync(path!, CancellationToken.None));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task TheStorageDirectoryDefaultsToAppDataSafetySheetsUnderTheApplicationDirectory(string? configured)
    {
        var store = new FileSystemSafetySheetFileStore(Options.Create(new SafetySheetStorageOptions { Directory = configured }));
        var folder = "default-test-" + Guid.NewGuid().ToString("N");
        var path = Path.Combine(AppContext.BaseDirectory, "App_Data", "safety-sheets", folder);
        try
        {
            await store.SaveAsync(folder + "/file.pdf", new byte[] { 7 }, CancellationToken.None);

            Assert.True(File.Exists(Path.Combine(path, "file.pdf")));
            Assert.Equal([7], await store.ReadAsync(folder + "/file.pdf", CancellationToken.None));
        }
        finally
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
    }

    private FileSystemSafetySheetFileStore Store() => new(Options.Create(new SafetySheetStorageOptions { Directory = _root }));
}
