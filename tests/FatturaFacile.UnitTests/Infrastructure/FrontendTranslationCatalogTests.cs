// <copyright file="FrontendTranslationCatalogTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Infrastructure.Persistence.Seeding;

namespace FatturaFacile.UnitTests.Infrastructure;

public sealed class FrontendTranslationCatalogTests
{
    public static TheoryData<string> LanguageCodes => [.. FrontendTranslationCatalog.Languages];

    [Fact]
    public void Languages_AreTheFourUiLanguages() =>
        Assert.Equal(["it", "en", "de", "fr"], FrontendTranslationCatalog.Languages);

    [Fact]
    public void Languages_HaveIdenticalKeySets()
    {
        var italian = FrontendTranslationCatalog.ReadLanguage("it").Keys.ToHashSet(StringComparer.Ordinal);

        Assert.NotEmpty(italian);
        foreach (var language in FrontendTranslationCatalog.Languages)
        {
            var keys = FrontendTranslationCatalog.ReadLanguage(language).Keys.ToHashSet(StringComparer.Ordinal);
            Assert.True(italian.SetEquals(keys), $"The '{language}' dictionary has a different key set than 'it': {Differences(italian, keys)}");
        }
    }

    [Theory]
    [MemberData(nameof(LanguageCodes))]
    public void Language_HasNoEmptyValuesAndWellFormedKeys(string language)
    {
        var dictionary = FrontendTranslationCatalog.ReadLanguage(language);

        Assert.DoesNotContain(dictionary, pair => string.IsNullOrWhiteSpace(pair.Value));
        Assert.DoesNotContain(dictionary, pair => pair.Key.Length == 0 || !string.Equals(pair.Key, pair.Key.Trim(), StringComparison.Ordinal) || pair.Key[0] == '.' || !pair.Key.Contains('.', StringComparison.Ordinal));
    }

    [Fact]
    public void Languages_UseTheSamePlaceholdersForEveryKey()
    {
        var italian = FrontendTranslationCatalog.ReadLanguage("it");
        var broken = new List<string>();
        foreach (var (key, text) in italian)
        {
            var expected = MessagePlaceholders.Extract(text);
            foreach (var language in FrontendTranslationCatalog.Languages.Where(l => !string.Equals(l, "it", StringComparison.Ordinal)))
            {
                if (!expected.SequenceEqual(MessagePlaceholders.Extract(FrontendTranslationCatalog.ReadLanguage(language)[key]), StringComparer.Ordinal))
                {
                    broken.Add($"{language}:{key}");
                }
            }
        }

        Assert.True(broken.Count == 0, "Placeholders differ from the Italian text: " + string.Join(", ", broken.Take(20)));
    }

    [Fact]
    public void ReadLanguage_IsCached() =>
        Assert.Same(FrontendTranslationCatalog.ReadLanguage("en"), FrontendTranslationCatalog.ReadLanguage("en"));

    [Theory]
    [InlineData("xx")]
    [InlineData("it-CH")]
    public void ReadLanguage_UnsupportedLanguage_Throws(string language) =>
        Assert.Throws<ArgumentException>(() => FrontendTranslationCatalog.ReadLanguage(language));

    [Fact]
    public void ReadLanguage_BlankLanguage_Throws() =>
        Assert.Throws<ArgumentException>(() => FrontendTranslationCatalog.ReadLanguage(" "));

    [Fact]
    public void Derive_SwissGermanHasNoSharpS()
    {
        Assert.Equal("Strasse und STRASSE", FrontendTranslationCatalog.Derive(LocaleCode.GermanSwitzerland, "Straße und STRAẞE"));
        Assert.Equal("Straße", FrontendTranslationCatalog.Derive(LocaleCode.English, "Straße"));
        Assert.Equal("Straße", FrontendTranslationCatalog.Derive(LocaleCode.ItalianItaly, "Straße"));
    }

    [Fact]
    public void Derive_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => FrontendTranslationCatalog.Derive(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => FrontendTranslationCatalog.Derive(LocaleCode.English, null!));
    }

    [Fact]
    public void Entries_ForEveryLocaleCoverTheWholeLanguage()
    {
        foreach (var locale in LocaleCode.Supported)
        {
            var entries = FrontendTranslationCatalog.Entries(locale).ToList();

            Assert.Equal(FrontendTranslationCatalog.ReadLanguage(locale.Language).Count, entries.Count);
        }
    }

    [Fact]
    public void Entries_OfSwissGerman_NeverContainTheSharpS() =>
        Assert.DoesNotContain(FrontendTranslationCatalog.Entries(LocaleCode.GermanSwitzerland), pair => pair.Value.Contains('ß', StringComparison.Ordinal));

    [Fact]
    public void Entries_OfItalianLocales_AreTheSame() =>
        Assert.Equal(
            FrontendTranslationCatalog.Entries(LocaleCode.ItalianSwitzerland).OrderBy(p => p.Key, StringComparer.Ordinal),
            FrontendTranslationCatalog.Entries(LocaleCode.ItalianItaly).OrderBy(p => p.Key, StringComparer.Ordinal));

    [Fact]
    public void Entries_WithGroup_ReturnOnlyThatGroup()
    {
        var all = FrontendTranslationCatalog.Entries(LocaleCode.English).ToList();
        var group = all[0].Key[..all[0].Key.IndexOf('.', StringComparison.Ordinal)];

        var entries = FrontendTranslationCatalog.Entries(LocaleCode.English, group).ToList();

        Assert.NotEmpty(entries);
        Assert.All(entries, pair => Assert.StartsWith(group + ".", pair.Key, StringComparison.Ordinal));
        Assert.Equal(all.Count(pair => pair.Key.StartsWith(group + ".", StringComparison.Ordinal)), entries.Count);
        Assert.Empty(FrontendTranslationCatalog.Entries(LocaleCode.English, "no-such-group"));
    }

    [Fact]
    public void Entries_NullLocale_Throws() =>
        Assert.Throws<ArgumentNullException>(() => FrontendTranslationCatalog.Entries(null!));

    private static string Differences(HashSet<string> expected, HashSet<string> actual) =>
        string.Join(", ", expected.Except(actual).Take(5).Select(k => "-" + k).Concat(actual.Except(expected).Take(5).Select(k => "+" + k)));
}
