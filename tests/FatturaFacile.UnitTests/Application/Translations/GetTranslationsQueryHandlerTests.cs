// <copyright file="GetTranslationsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Translations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.UnitTests.Application.Translations;

public sealed class GetTranslationsQueryHandlerTests
{
    private readonly Mock<ITranslator> _translator = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => new GetTranslationsQueryHandler(_translator.Object).Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_SupportedLocale_ReturnsBundleForCanonicalLocale()
    {
        var bundle = new Dictionary<string, string>(StringComparer.Ordinal) { ["messages.hello"] = "Hallo" };
        _translator.Setup(t => t.GetBundleAsync(LocaleCode.GermanSwitzerland, "messages", It.IsAny<CancellationToken>())).ReturnsAsync(bundle);

        var result = await new GetTranslationsQueryHandler(_translator.Object).Handle(new GetTranslationsQuery("DE-ch", "messages"), CancellationToken.None);

        Assert.Equal("de-CH", result.Locale);
        Assert.Equal("messages", result.Group);
        Assert.Same(bundle, result.Translations);
    }

    [Fact]
    public async Task Handle_WithoutGroup_PassesNullGroup()
    {
        _translator
            .Setup(t => t.GetBundleAsync(LocaleCode.English, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Dictionary<string, string>(StringComparer.Ordinal));

        var result = await new GetTranslationsQueryHandler(_translator.Object).Handle(new GetTranslationsQuery("en", Group: null), CancellationToken.None);

        Assert.Null(result.Group);
        Assert.Empty(result.Translations);
    }

    [Fact]
    public async Task Handle_UnsupportedLocale_ThrowsBusinessRuleViolation()
    {
        var exception = await Assert.ThrowsAsync<BusinessRuleViolationException>(
            () => new GetTranslationsQueryHandler(_translator.Object).Handle(new GetTranslationsQuery("xx", Group: null), CancellationToken.None));

        Assert.Equal("unsupported_locale", exception.Code);
        _translator.VerifyNoOtherCalls();
    }
}
