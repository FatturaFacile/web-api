// <copyright file="ImportChartTemplateCommandValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Templates;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ImportChartTemplateCommandValidatorTests
{
    private readonly ImportChartTemplateCommandValidator _validator = new();

    [Theory]
    [InlineData(null)]
    [InlineData("it")]
    [InlineData("en")]
    [InlineData("de")]
    [InlineData("fr")]
    public void Validate_AcceptsTheSupportedLanguages(string? language) =>
        Assert.True(_validator.Validate(new ImportChartTemplateCommand("ch_kmu_pme", null, language, "it")).IsValid);

    [Fact]
    public void Validate_RejectsAnUnsupportedLanguage()
    {
        var result = _validator.Validate(new ImportChartTemplateCommand("ch_kmu_pme", null, "es", "it"));

        Assert.Equal(["locale"], result.Errors.Select(e => e.PropertyName));
    }
}
