// <copyright file="PrintLogoTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.PrintDesigner;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.PrintDesigner;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.UnitTests.PrintDesigner;

/// <summary>The logos of the letterhead profiles: the format rules, the validation of an upload and the four handlers.</summary>
public sealed class PrintLogoTests
{
    private const string StoredName = "0123456789abcdef0123456789abcdef.png";

    private readonly Guid _tenantId = Guid.NewGuid();
    private readonly Mock<IPrintAssetStore> _assets = new();
    private readonly Mock<IRepository<TenantLetterheadProfile>> _profiles = new();
    private readonly Mock<ITenantProvider> _tenantProvider = new();

    public PrintLogoTests()
    {
        _ = _tenantProvider.SetupGet(provider => provider.TenantId).Returns(_tenantId);
        _ = _profiles
            .Setup(repository => repository.ListAsync(It.IsAny<Expression<Func<TenantLetterheadProfile, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([]);
        _ = _assets.Setup(store => store.ListAsync(_tenantId, PrintLogoRules.Folder, It.IsAny<CancellationToken>())).ReturnsAsync([]);
    }

    [Fact]
    public void TheFormatOfAFile_IsRecognisedByItsFirstBytes()
    {
        Assert.Equal("png", PrintLogoRules.Detect(Png()));
        Assert.Equal("jpg", PrintLogoRules.Detect(PrintTestImages.Jpeg(4, 4)));
        Assert.Equal("gif", PrintLogoRules.Detect(PrintTestImages.Gif(1, 1, [0, 0, 0, 255, 255, 255, 0, 0, 0, 1, 1, 1], [0])));
        Assert.Equal("svg", PrintLogoRules.Detect("  <svg xmlns=\"http://www.w3.org/2000/svg\"/>"u8));
        Assert.Null(PrintLogoRules.Detect("plain"u8));
        Assert.Null(PrintLogoRules.Detect([]));
    }

    [Theory]
    [InlineData("0123456789abcdef0123456789abcdef.png", true)]
    [InlineData("0123456789abcdef0123456789abcdef.jpg", true)]
    [InlineData("0123456789abcdef0123456789abcdef.gif", true)]
    [InlineData("0123456789abcdef0123456789abcdef.svg", true)]
    [InlineData("0123456789abcdef0123456789abcdef.jpeg", false)]
    [InlineData("0123456789ABCDEF0123456789abcdef.png", false)]
    [InlineData("../0123456789abcdef0123456789abcdef.png", false)]
    [InlineData("logo.png", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void OnlyTheNamesTheModuleGenerates_AreStoredNames(string? name, bool expected) =>
        Assert.Equal(expected, PrintLogoRules.IsStoredName(name));

    [Theory]
    [InlineData("a.png", "image/png")]
    [InlineData("a.GIF", "image/gif")]
    [InlineData("a.svg", "image/svg+xml")]
    [InlineData("a.jpg", "image/jpeg")]
    [InlineData("a.bin", "image/jpeg")]
    public void TheMediaType_FollowsTheExtension(string name, string expected)
    {
        Assert.Equal(expected, PrintLogoRules.ContentTypeOf(name));
        Assert.Equal("logos/" + name, PrintLogoRules.PathOf(name));
    }

    [Fact]
    public void TheMediaType_RefusesNull() => _ = Assert.Throws<ArgumentNullException>(() => PrintLogoRules.ContentTypeOf(null!));

    [Fact]
    public async Task AnUpload_IsValidatedForPresenceSizeTypeAndContent()
    {
        var validator = new UploadPrintLogoCommandValidator();

        var valid = await validator.ValidateAsync(new UploadPrintLogoCommand("logo.PNG", Png()));
        var empty = await validator.ValidateAsync(new UploadPrintLogoCommand("logo.png", ReadOnlyMemory<byte>.Empty));
        var big = await validator.ValidateAsync(new UploadPrintLogoCommand("logo.png", new byte[PrintLogoRules.MaxBytes + 1]));
        var extension = await validator.ValidateAsync(new UploadPrintLogoCommand("logo.exe", Png()));
        var noName = await validator.ValidateAsync(new UploadPrintLogoCommand(null, Png()));
        var garbage = await validator.ValidateAsync(new UploadPrintLogoCommand("logo.png", "not a picture"u8.ToArray()));
        var unreadable = await validator.ValidateAsync(new UploadPrintLogoCommand("logo.png", PrintTestImages.Png(2, 2, colorType: 3, (x, _) => [(byte)x])));

        Assert.True(valid.IsValid);
        Assert.Equal("The file field is required.", Assert.Single(empty.Errors).ErrorMessage);
        Assert.Equal("The file field must not be greater than 2048 kilobytes.", Assert.Single(big.Errors).ErrorMessage);
        Assert.Equal("The file field must be a file of type: png, jpg, jpeg, gif, svg.", Assert.Single(extension.Errors).ErrorMessage);
        Assert.False(noName.IsValid);
        Assert.Equal("The file field must be a valid image that can be printed.", Assert.Single(garbage.Errors).ErrorMessage);
        Assert.Equal("file", Assert.Single(unreadable.Errors).PropertyName);
    }

    [Fact]
    public async Task AnUpload_StoresTheLogoUnderAGeneratedNameOfTheDetectedType()
    {
        var clock = new FixedClock(new DateTimeOffset(2026, 3, 1, 10, 0, 0, TimeSpan.Zero));
        byte[]? written = null;
        string? writtenPath = null;
        _ = _assets
            .Setup(store => store.WriteAsync(_tenantId, It.IsAny<string>(), It.IsAny<byte[]>(), It.IsAny<CancellationToken>()))
            .Callback<Guid, string, byte[], CancellationToken>((_, path, content, _) => (writtenPath, written) = (path, content))
            .Returns(Task.CompletedTask);
        var handler = new UploadPrintLogoCommandHandler(_assets.Object, _tenantProvider.Object, clock);

        var logo = await handler.Handle(new UploadPrintLogoCommand("My Logo.JPG", Png()), CancellationToken.None);

        Assert.Matches("^[0-9a-f]{32}\\.png$", logo.Name);
        Assert.Equal("logos/" + logo.Name, logo.Path);
        Assert.Equal(logo.Path, writtenPath);
        Assert.Equal(Png(), written);
        Assert.Equal("image/png", logo.ContentType);
        Assert.Equal(Png().Length, logo.SizeBytes);
        Assert.Equal(clock.GetUtcNow(), logo.UploadedAt);
        Assert.False(logo.InUse);
    }

    [Fact]
    public async Task AnUpload_IsRefusedWhenTheCompanyStoresTheMostItMay_OrTheTypeIsUnknown_OrThereIsNoCompany()
    {
        var handler = new UploadPrintLogoCommandHandler(_assets.Object, _tenantProvider.Object, TimeProvider.System);
        _ = _assets.Setup(store => store.ListAsync(_tenantId, PrintLogoRules.Folder, It.IsAny<CancellationToken>()))
            .ReturnsAsync([.. Enumerable.Range(0, PrintLogoRules.MaxLogos).Select(index => new PrintAssetInfo($"logos/{index.ToString(CultureInfo.InvariantCulture)}", 1, DateTimeOffset.UnixEpoch))]);

        var full = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new UploadPrintLogoCommand("a.png", Png()), CancellationToken.None));
        _ = _assets.Setup(store => store.ListAsync(_tenantId, PrintLogoRules.Folder, It.IsAny<CancellationToken>())).ReturnsAsync([]);
        var unknown = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => handler.Handle(new UploadPrintLogoCommand("a.png", "text"u8.ToArray()), CancellationToken.None));
        _ = _tenantProvider.SetupGet(provider => provider.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new UploadPrintLogoCommand("a.png", Png()), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.Equal("logo_limit_reached", full.Code);
        Assert.Equal("logo_type_unsupported", unknown.Code);
    }

    [Fact]
    public async Task TheList_ShowsTheStoredLogosNewestFirst_AndWhichOnesAProfileUses()
    {
        const string used = "logos/" + StoredName;
        const string other = "logos/fedcba9876543210fedcba9876543210.svg";
        _ = _assets.Setup(store => store.ListAsync(_tenantId, PrintLogoRules.Folder, It.IsAny<CancellationToken>())).ReturnsAsync(
        [
            new PrintAssetInfo(used, 10, new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)),
            new PrintAssetInfo(other, 20, new DateTimeOffset(2026, 2, 1, 0, 0, 0, TimeSpan.Zero)),
            new PrintAssetInfo("logos/readme.txt", 5, new DateTimeOffset(2026, 3, 1, 0, 0, 0, TimeSpan.Zero)),
        ]);
        _ = _profiles
            .Setup(repository => repository.ListAsync(It.IsAny<Expression<Func<TenantLetterheadProfile, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new TenantLetterheadProfile { BrandName = "A", SecondaryLogoPath = used }, new TenantLetterheadProfile { BrandName = "B" }]);
        var handler = new ListPrintLogosQueryHandler(_assets.Object, _profiles.Object, _tenantProvider.Object);

        var logos = await handler.Handle(new ListPrintLogosQuery(), CancellationToken.None);

        Assert.Equal([other, used], logos.Select(logo => logo.Path));
        Assert.Equal(["fedcba9876543210fedcba9876543210.svg", StoredName], logos.Select(logo => logo.Name));
        Assert.Equal(["image/svg+xml", "image/png"], logos.Select(logo => logo.ContentType));
        Assert.Equal([false, true], logos.Select(logo => logo.InUse));
        Assert.Equal([20L, 10L], logos.Select(logo => logo.SizeBytes));
    }

    [Fact]
    public async Task TheList_IsEmptyWithoutACompany_AndRefusesNull()
    {
        _ = _tenantProvider.SetupGet(provider => provider.TenantId).Returns((Guid?)null);
        var handler = new ListPrintLogosQueryHandler(_assets.Object, _profiles.Object, _tenantProvider.Object);

        Assert.Empty(await handler.Handle(new ListPrintLogosQuery(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task AStoredLogo_IsReadWithItsMediaType()
    {
        _ = _assets.Setup(store => store.ReadAsync(_tenantId, "logos/" + StoredName, It.IsAny<CancellationToken>())).ReturnsAsync([1, 2, 3]);
        var handler = new GetPrintLogoQueryHandler(_assets.Object, _tenantProvider.Object);

        var file = await handler.Handle(new GetPrintLogoQuery(StoredName), CancellationToken.None);

        Assert.Equal((StoredName, "image/png"), (file.Name, file.ContentType));
        Assert.Equal([1, 2, 3], file.Content.ToArray());
    }

    [Fact]
    public async Task AMissingOrForeignNameOrAMissingFile_IsALogoThatDoesNotExist()
    {
        var handler = new GetPrintLogoQueryHandler(_assets.Object, _tenantProvider.Object);
        _ = _assets.Setup(store => store.ReadAsync(_tenantId, It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync((byte[]?)null);

        var absent = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPrintLogoQuery(StoredName), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPrintLogoQuery("../secret.png"), CancellationToken.None));
        _ = _tenantProvider.SetupGet(provider => provider.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPrintLogoQuery(StoredName), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.Equal("logo_not_found", absent.Code);
        _assets.Verify(store => store.ReadAsync(It.IsAny<Guid>(), It.Is<string>(path => path.Contains("..", StringComparison.Ordinal)), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ALogoThatNoProfileUses_IsDeleted()
    {
        _ = _assets.Setup(store => store.DeleteAsync(_tenantId, "logos/" + StoredName, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new DeletePrintLogoCommandHandler(_assets.Object, _profiles.Object, _tenantProvider.Object);

        var result = await handler.Handle(new DeletePrintLogoCommand(StoredName), CancellationToken.None);

        Assert.Equal(Unit.Value, result);
        _assets.Verify(store => store.DeleteAsync(_tenantId, "logos/" + StoredName, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ALogoThatAProfileUses_IsNotDeleted_AndAMissingOneDoesNotExist()
    {
        var handler = new DeletePrintLogoCommandHandler(_assets.Object, _profiles.Object, _tenantProvider.Object);
        _ = _assets.Setup(store => store.DeleteAsync(_tenantId, It.IsAny<string>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeletePrintLogoCommand(StoredName), CancellationToken.None));
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeletePrintLogoCommand("x.png"), CancellationToken.None));
        _ = _profiles
            .Setup(repository => repository.ListAsync(It.IsAny<Expression<Func<TenantLetterheadProfile, bool>>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync([new TenantLetterheadProfile { BrandName = "A", LogoAssetPath = "logos/" + StoredName }]);
        var inUse = await Assert.ThrowsAsync<ConflictException>(() => handler.Handle(new DeletePrintLogoCommand(StoredName), CancellationToken.None));
        _ = _tenantProvider.SetupGet(provider => provider.TenantId).Returns((Guid?)null);
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeletePrintLogoCommand(StoredName), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));

        Assert.Equal("logo_not_found", missing.Code);
        Assert.Equal("logo_in_use", inUse.Code);
        _assets.Verify(store => store.DeleteAsync(_tenantId, It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    private static byte[] Png() => PrintTestImages.Png(2, 2, colorType: 2, (x, y) => [(byte)x, (byte)y, 9]);

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
