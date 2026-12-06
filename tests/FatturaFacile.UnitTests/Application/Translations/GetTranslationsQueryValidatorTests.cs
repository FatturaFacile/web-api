// <copyright file="GetTranslationsQueryValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Translations;

namespace FatturaFacile.UnitTests.Application.Translations;

public sealed class GetTranslationsQueryValidatorTests
{
    private readonly GetTranslationsQueryValidator _validator = new();

    [Theory]
    [InlineData("it-CH", null)]
    [InlineData("en", "messages")]
    [InlineData("de-CH", "sales.invoice_lines-v2")]
    public void Validate_ValidQuery_Passes(string locale, string? group) =>
        Assert.True(_validator.Validate(new GetTranslationsQuery(locale, group)).IsValid);

    [Theory]
    [InlineData("")]
    [InlineData("es-ES")]
    public void Validate_InvalidLocale_Fails(string locale)
    {
        var result = _validator.Validate(new GetTranslationsQuery(locale, Group: null));

        Assert.False(result.IsValid);
        Assert.All(result.Errors, e => Assert.Equal(nameof(GetTranslationsQuery.Locale), e.PropertyName));
    }

    [Theory]
    [InlineData("Messages")]
    [InlineData("bad group")]
    [InlineData("")]
    public void Validate_InvalidGroup_Fails(string group)
    {
        var result = _validator.Validate(new GetTranslationsQuery("it-CH", group));

        Assert.False(result.IsValid);
        Assert.All(result.Errors, e => Assert.Equal(nameof(GetTranslationsQuery.Group), e.PropertyName));
    }

    [Fact]
    public void Validate_TooLongGroup_Fails() =>
        Assert.False(_validator.Validate(new GetTranslationsQuery("it-CH", new string('a', 101))).IsValid);
}
