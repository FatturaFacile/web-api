// <copyright file="SeededDictionaryExporterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Infrastructure.Persistence.Seeding;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>
/// The export of the seeded UI dictionaries: the locale of each language, the deterministic JSON and the written files.
/// </summary>
public sealed class SeededDictionaryExporterTests
{
    private static readonly string[] Files = ["de.json", "en.json", "fr.json", "it.json"];

    [Fact]
    public void EachLanguage_HasItsLocale()
    {
        Assert.Equal(LocaleCode.ItalianItaly, SeededDictionaryExporter.LocaleOf("it"));
        Assert.Equal(LocaleCode.English, SeededDictionaryExporter.LocaleOf("en"));
        Assert.Equal(LocaleCode.GermanSwitzerland, SeededDictionaryExporter.LocaleOf("de"));
        Assert.Equal(LocaleCode.FrenchSwitzerland, SeededDictionaryExporter.LocaleOf("fr"));
        _ = Assert.Throws<ArgumentException>(() => SeededDictionaryExporter.LocaleOf("es"));
        _ = Assert.Throws<ArgumentException>(() => SeededDictionaryExporter.LocaleOf(" "));
    }

    [Fact]
    public void TheJson_HasSortedKeysAndLineFeeds()
    {
        var json = SeededDictionaryExporter.Serialize(new Dictionary<string, string>(StringComparer.Ordinal) { ["B.KEY"] = "<b>", ["A.KEY"] = "a" });

        Assert.Equal("{\n  \"A.KEY\": \"a\",\n  \"B.KEY\": \"<b>\"\n}\n", json);
        _ = Assert.Throws<ArgumentNullException>(() => SeededDictionaryExporter.Serialize(null!));
    }

    [Fact]
    public void Export_WritesOnlyTheFilesThatChanged()
    {
        var directory = Path.Combine(Path.GetTempPath(), "ff-i18n-" + Guid.NewGuid().ToString("N"));
        try
        {
            var first = SeededDictionaryExporter.Export(directory);
            var english = Path.Combine(directory, "en.json");
            File.WriteAllText(english, File.ReadAllText(english).ReplaceLineEndings("\r\n"));
            var unchanged = SeededDictionaryExporter.Export(directory);
            File.WriteAllText(english, "{}");
            var changed = SeededDictionaryExporter.Export(directory);

            Assert.Equal(Files, first.Select(Path.GetFileName).Order(StringComparer.Ordinal));
            Assert.Empty(unchanged);
            Assert.Equal(english, Assert.Single(changed));
            Assert.Equal(SeededDictionaryExporter.Serialize(SeededDictionaryExporter.Build("en")), File.ReadAllText(english));
            Assert.NotEmpty(SeededDictionaryExporter.Build("de"));
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }

        _ = Assert.Throws<ArgumentException>(() => SeededDictionaryExporter.Export(" "));
    }
}
