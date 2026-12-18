// <copyright file="SeededDictionaryExporterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Infrastructure.Persistence.Seeding;

namespace FatturaFacile.UnitTests.Infrastructure;

public sealed class SeededDictionaryExporterTests
{
    public static TheoryData<string> LanguageCodes => [.. FrontendTranslationCatalog.Languages];

    [Theory]
    [InlineData("it", "it-IT")]
    [InlineData("en", "en")]
    [InlineData("de", "de-CH")]
    [InlineData("fr", "fr-CH")]
    public void LocaleOf_MapsTheLanguageToItsSeededLocale(string language, string locale) =>
        Assert.Equal(locale, SeededDictionaryExporter.LocaleOf(language).Value);

    [Fact]
    public void LocaleOf_InvalidLanguage_Throws()
    {
        Assert.Throws<ArgumentException>(() => SeededDictionaryExporter.LocaleOf("xx"));
        Assert.Throws<ArgumentException>(() => SeededDictionaryExporter.LocaleOf(" "));
    }

    [Fact]
    public void Build_FourLanguagesHaveIdenticalKeysNoEmptyValuesAndSamePlaceholders()
    {
        var dictionaries = FrontendTranslationCatalog.Languages.ToDictionary(l => l, SeededDictionaryExporter.Build, StringComparer.Ordinal);
        var italian = dictionaries["it"];

        Assert.NotEmpty(italian);
        foreach (var (language, dictionary) in dictionaries)
        {
            Assert.True(italian.Keys.SequenceEqual(dictionary.Keys, StringComparer.Ordinal), $"'{language}' has a different key set than 'it'.");
            Assert.DoesNotContain(dictionary, pair => string.IsNullOrWhiteSpace(pair.Value));
        }

        var broken = italian
            .Where(pair => dictionaries.Values.Any(other => !MessagePlaceholders.Extract(pair.Value).SequenceEqual(MessagePlaceholders.Extract(other[pair.Key]), StringComparer.Ordinal)))
            .Select(pair => pair.Key)
            .Take(20)
            .ToList();
        Assert.True(broken.Count == 0, "Placeholders differ across languages: " + string.Join(", ", broken));
    }

    [Theory]
    [MemberData(nameof(LanguageCodes))]
    public void Build_IsSortedAndSeedsOverrideTheCatalog(string language)
    {
        var dictionary = SeededDictionaryExporter.Build(language);
        var locale = SeededDictionaryExporter.LocaleOf(language);
        var seeds = SeedData.ReadCoreTranslations()[locale.Value];

        Assert.Equal(dictionary.Keys.Order(StringComparer.Ordinal), dictionary.Keys);
        Assert.All(seeds, pair => Assert.Equal(pair.Value, dictionary[pair.Key]));
    }

    [Fact]
    public void Serialize_IsDeterministicSortedAndLfTerminated()
    {
        var json = SeededDictionaryExporter.Serialize(new Dictionary<string, string>(StringComparer.Ordinal) { ["b.key"] = "Caffè <x> & \"q\"", ["a.key"] = "line1\nline2" });

        Assert.EndsWith("}\n", json, StringComparison.Ordinal);
        Assert.DoesNotContain('\r', json);
        Assert.True(json.IndexOf("a.key", StringComparison.Ordinal) < json.IndexOf("b.key", StringComparison.Ordinal));
        Assert.Contains("Caffè <x> & \\\"q\\\"", json, StringComparison.Ordinal);
        var parsed = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
        Assert.Equal("line1\nline2", parsed!["a.key"]);
    }

    [Fact]
    public void Serialize_NullDictionary_Throws() =>
        Assert.Throws<ArgumentNullException>(() => SeededDictionaryExporter.Serialize(null!));

    [Fact]
    public void Export_WritesTheFourFilesAndLeavesUpToDateFilesUntouched()
    {
        var directory = Path.Combine(Path.GetTempPath(), "i18n-export-" + Guid.NewGuid().ToString("N"));
        try
        {
            var first = SeededDictionaryExporter.Export(directory);
            var second = SeededDictionaryExporter.Export(directory);

            Assert.Equal(4, first.Count);
            Assert.Empty(second);
            foreach (var language in FrontendTranslationCatalog.Languages)
            {
                Assert.Equal(SeededDictionaryExporter.Serialize(SeededDictionaryExporter.Build(language)), File.ReadAllText(Path.Combine(directory, language + ".json")));
            }

            // A stale file is rewritten; a file with CRLF line endings (a Windows checkout) counts as up to date.
            File.WriteAllText(Path.Combine(directory, "it.json"), "{}");
            File.WriteAllText(Path.Combine(directory, "en.json"), File.ReadAllText(Path.Combine(directory, "en.json")).ReplaceLineEndings("\r\n"));
            var third = SeededDictionaryExporter.Export(directory);

            Assert.Equal([Path.Combine(directory, "it.json")], third);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, recursive: true);
            }
        }
    }

    [Fact]
    public void Export_BlankDirectory_Throws() =>
        Assert.Throws<ArgumentException>(() => SeededDictionaryExporter.Export(" "));

    [Theory]
    [MemberData(nameof(LanguageCodes))]
    public void CommittedExport_IsUpToDate(string language)
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "FatturaFacile.Api.slnx")))
        {
            root = root.Parent;
        }

        Assert.NotNull(root);
        var path = Path.Combine(root.FullName, "docs", "i18n", language + ".json");
        Assert.True(File.Exists(path), $"{path} is missing: build src/FatturaFacile.Api in Release (it exports docs/i18n) and commit the result.");
        var committed = File.ReadAllText(path).ReplaceLineEndings("\n");

        Assert.True(
            string.Equals(SeededDictionaryExporter.Serialize(SeededDictionaryExporter.Build(language)), committed, StringComparison.Ordinal),
            $"docs/i18n/{language}.json is stale: build src/FatturaFacile.Api in Release (it regenerates docs/i18n) and commit the result.");
    }
}
