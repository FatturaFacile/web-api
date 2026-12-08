// <copyright file="SwissVatQuadraturaTranslatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SwissVat;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.SwissVat.Returns;

public sealed class SwissVatQuadraturaTranslatorTests
{
    [Fact]
    public async Task Translate_FillsTheMessagesAndKeepsTheKeyWhenMissing()
    {
        var world = new SwissVatHarness();
        world.Translator
            .Setup(t => t.TranslateAsync("known", It.IsAny<LocaleCode?>(), It.IsAny<IReadOnlyDictionary<string, object?>?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("Translated");
        var report = new QuadraturaReportDto(false, [new("Q1", "blocker", false, "1", "2", "1", "known"), new("Q2", "warning", false, "1", "2", "1", "unknown")], 1, 1);

        var translated = await world.QuadraturaTranslator.TranslateAsync(report, CancellationToken.None);

        Assert.Equal(["Translated", "unknown"], translated.Checks.Select(c => c.Message));
        Assert.Equal("Translated", Assert.Single(translated.Blockers).Message);
        Assert.Equal("unknown", Assert.Single(translated.Warnings).Message);
        await Assert.ThrowsAsync<ArgumentNullException>(() => world.QuadraturaTranslator.TranslateAsync(null!, CancellationToken.None));
    }
}
