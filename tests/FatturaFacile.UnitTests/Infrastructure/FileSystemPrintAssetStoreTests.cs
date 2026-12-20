// <copyright file="FileSystemPrintAssetStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Infrastructure.PrintDesigner;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>The file store of the letterhead pictures: one directory per company, nothing outside it.</summary>
public sealed class FileSystemPrintAssetStoreTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "fatturafacile-print-assets-" + Guid.NewGuid().ToString("N"));
    private readonly Guid _tenant = Guid.NewGuid();

    public void Dispose()
    {
        if (Directory.Exists(_root))
        {
            Directory.Delete(_root, recursive: true);
        }
    }

    [Fact]
    public async Task APicture_IsReadFromTheDirectoryOfTheCompany()
    {
        var folder = Path.Combine(_root, _tenant.ToString("D"), "brand");
        _ = Directory.CreateDirectory(folder);
        await File.WriteAllBytesAsync(Path.Combine(folder, "logo.png"), [1, 2, 3]);

        var bytes = await Store().ReadAsync(_tenant, "brand/logo.png", CancellationToken.None);

        Assert.Equal([1, 2, 3], bytes);
    }

    [Fact]
    public async Task AMissingPicture_IsNotRead()
    {
        Assert.Null(await Store().ReadAsync(_tenant, "nothing.png", CancellationToken.None));
        Assert.Null(await Store().ReadAsync(Guid.NewGuid(), "logo.png", CancellationToken.None));
    }

    [Fact]
    public async Task APictureOfAnotherCompany_IsNotRead()
    {
        var other = Guid.NewGuid();
        _ = Directory.CreateDirectory(Path.Combine(_root, other.ToString("D")));
        await File.WriteAllBytesAsync(Path.Combine(_root, other.ToString("D"), "secret.png"), [9]);

        Assert.Null(await Store().ReadAsync(_tenant, "../" + other.ToString("D") + "/secret.png", CancellationToken.None));
        Assert.Equal([9], await Store().ReadAsync(other, "secret.png", CancellationToken.None));
    }

    [Fact]
    public async Task APathThatLeavesTheDirectory_IsNotRead()
    {
        _ = Directory.CreateDirectory(_root);
        await File.WriteAllBytesAsync(Path.Combine(_root, "outside.png"), [7]);
        var rooted = Path.Combine(_root, "outside.png");

        Assert.Null(await Store().ReadAsync(_tenant, "../../outside.png", CancellationToken.None));
        Assert.Null(await Store().ReadAsync(_tenant, rooted, CancellationToken.None));
    }

    [Fact]
    public async Task APictureOverTheSizeLimit_IsNotRead()
    {
        var folder = Path.Combine(_root, _tenant.ToString("D"));
        _ = Directory.CreateDirectory(folder);
        await File.WriteAllBytesAsync(Path.Combine(folder, "big.png"), new byte[11]);
        await File.WriteAllBytesAsync(Path.Combine(folder, "small.png"), new byte[10]);
        var store = new FileSystemPrintAssetStore(Options.Create(new PrintAssetStorageOptions { Directory = _root, MaxBytes = 10 }));

        Assert.Null(await store.ReadAsync(_tenant, "big.png", CancellationToken.None));
        Assert.Equal(10, (await store.ReadAsync(_tenant, "small.png", CancellationToken.None))!.Length);
    }

    [Fact]
    public async Task WithoutADirectory_TheStoreLooksBesideTheApplication()
    {
        var store = new FileSystemPrintAssetStore(Options.Create(new PrintAssetStorageOptions()));

        Assert.Null(await store.ReadAsync(_tenant, "logo.png", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(async () => _ = await store.ReadAsync(_tenant, null!, CancellationToken.None));
    }

    [Fact]
    public async Task APicture_IsWrittenListedAndDeleted()
    {
        var store = Store();

        await store.WriteAsync(_tenant, "logos/a.png", [1, 2], CancellationToken.None);
        await store.WriteAsync(_tenant, "logos/b.svg", [3], CancellationToken.None);
        var listed = await store.ListAsync(_tenant, "logos", CancellationToken.None);
        var deleted = await store.DeleteAsync(_tenant, "logos/a.png", CancellationToken.None);
        var again = await store.DeleteAsync(_tenant, "logos/a.png", CancellationToken.None);

        Assert.Equal(["logos/a.png", "logos/b.svg"], listed.Select(file => file.Path).Order(StringComparer.Ordinal));
        Assert.Equal([2L, 1L], listed.OrderBy(file => file.Path, StringComparer.Ordinal).Select(file => file.Length));
        Assert.True(deleted);
        Assert.False(again);
        Assert.Equal([3], await store.ReadAsync(_tenant, "logos/b.svg", CancellationToken.None));
        Assert.Null(await store.ReadAsync(_tenant, "logos/a.png", CancellationToken.None));
    }

    [Fact]
    public async Task AFolderThatDoesNotExist_ListsNothing()
    {
        Assert.Empty(await Store().ListAsync(_tenant, "logos", CancellationToken.None));
        Assert.Empty(await Store().ListAsync(_tenant, "../..", CancellationToken.None));
    }

    [Fact]
    public async Task APictureIsNeverWrittenOrDeletedOutsideTheDirectoryOfTheCompany()
    {
        var store = Store();

        _ = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => store.WriteAsync(_tenant, "../escape.png", [1], CancellationToken.None));
        Assert.False(await store.DeleteAsync(_tenant, "../escape.png", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => store.WriteAsync(_tenant, null!, [1], CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => store.WriteAsync(_tenant, "a.png", null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => store.DeleteAsync(_tenant, null!, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => store.ListAsync(_tenant, null!, CancellationToken.None));
        Assert.False(File.Exists(Path.Combine(_root, "escape.png")));
    }

    private FileSystemPrintAssetStore Store() => new(Options.Create(new PrintAssetStorageOptions { Directory = _root }));
}
