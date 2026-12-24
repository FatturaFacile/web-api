// <copyright file="TranslationParityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Infrastructure.Persistence.Seeding;

namespace FatturaFacile.UnitTests.Infrastructure;

/// <summary>
/// Guards translation key parity across the five locales, including the keys restored by the audit against the legacy Laravel
/// seeders and the Angular frontend.
/// </summary>
public sealed class TranslationParityTests
{
    [Theory]
    [InlineData("AUTH.SUBMIT_BTN")]
    [InlineData("access.accept.title")]
    [InlineData("LOGISTICS.DOCUMENT_EMAILS.SEND")]
    [InlineData("RC.DETAIL.ACTIVATE")]
    [InlineData("RMA.BOARD.TITLE")]
    [InlineData("RES.A.add_charge_rate")]
    [InlineData("SBC.TITLE")]
    [InlineData("scrap_metal.menu.title")]
    [InlineData("memberAccess.module.wms")]
    [InlineData("RMA.STATUS.AWAITING_ARRIVAL")]
    [InlineData("TAX_ENGINE.REGIME.oss_union")]
    [InlineData("system.backups.status.completed")]
    public void RestoredKeys_AreSeededInEverySupportedLocale(string key)
    {
        foreach (var locale in LocaleCode.Supported)
        {
            var entries = FrontendTranslationCatalog.Entries(locale).ToDictionary(StringComparer.Ordinal);

            Assert.False(string.IsNullOrWhiteSpace(entries.GetValueOrDefault(key)), $"'{key}' is missing in '{locale.Value}'.");
        }
    }

    [Fact]
    public void Seeds_HaveIdenticalKeySetsInEverySupportedLocale()
    {
        var seeds = SeedData.ReadCoreTranslations();
        var all = seeds.Values.SelectMany(entries => entries.Keys).ToHashSet(StringComparer.Ordinal);

        foreach (var locale in LocaleCode.Supported)
        {
            var missing = all.Except(seeds[locale.Value].Keys, StringComparer.Ordinal).Take(10).ToList();

            Assert.True(missing.Count == 0, $"'{locale.Value}' lacks seeded keys: {string.Join(", ", missing)}");
        }
    }

    [Fact]
    public void RegionalVariants_OverrideOnlyTheSwissItalianWording()
    {
        var seeds = SeedData.ReadCoreTranslations();
        var swiss = seeds[LocaleCode.ItalianSwitzerland.Value]["NAV.FIDUCIARY_PORTAL"];
        var italian = seeds[LocaleCode.ItalianItaly.Value]["NAV.FIDUCIARY_PORTAL"];

        Assert.Equal("Portale Fiduciaria & Commercialista", swiss);
        Assert.NotEqual(swiss, italian);
    }
}
