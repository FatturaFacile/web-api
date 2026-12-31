// <copyright file="OutboxTranslationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Infrastructure.Persistence.Seeding;

namespace FatturaFacile.UnitTests.Outbox;

public sealed partial class OutboxTranslationTests
{
    private const string Resource = "FatturaFacile.Infrastructure.Seeding.translations.outbox.json";

    [GeneratedRegex(":[a-z_]+", RegexOptions.None, 1000)]
    private static partial Regex Placeholder { get; }

    [Fact]
    public void EveryKeyUsedByTheFeatureIsSeededInEveryLocale()
    {
        var used = Constants(typeof(OutboxErrors))
            .Concat(Constants(typeof(OutboxValidationKeys)))
            .Concat(Enum.GetNames<OutboxMessageStatus>().Select(s => "outbox.status." + s))
            .Concat(
            [
                "outbox.deadLetter",
                "outbox.messages.dead_letters_loaded",
                "outbox.messages.replayed",
                "outbox.messages.schemas_loaded",
                "outbox.messages.schema_loaded",
            ])
            .ToList();
        var seeds = SeedData.ReadCoreTranslations();

        Assert.Contains("event.schema.breaking", used);
        foreach (var locale in LocaleCode.Supported)
        {
            var missing = used.Where(k => string.IsNullOrWhiteSpace(seeds[locale.Value].GetValueOrDefault(k))).ToList();

            Assert.True(missing.Count == 0, $"'{locale.Value}' lacks: {string.Join(", ", missing)}");
        }
    }

    [Fact]
    public void TheFeatureSeedHasTheSameKeysAndPlaceholdersInTheFiveLocales()
    {
        using var stream = typeof(SeedData).Assembly.GetManifestResourceStream(Resource)!;
        var seed = JsonSerializer.Deserialize<Dictionary<string, Dictionary<string, string>>>(stream)!;

        Assert.Equal(LocaleCode.Supported.Select(l => l.Value).Order(StringComparer.Ordinal), seed.Keys.Order(StringComparer.Ordinal));
        var reference = seed["en"];
        foreach (var (locale, entries) in seed)
        {
            Assert.Equal(reference.Keys.Order(StringComparer.Ordinal), entries.Keys.Order(StringComparer.Ordinal));
            Assert.All(entries, e => Assert.True(
                Placeholders(e.Value).SequenceEqual(Placeholders(reference[e.Key])),
                $"'{e.Key}' has other placeholders in '{locale}'."));
        }
    }

    private static IEnumerable<string> Constants(Type type) => type
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(f => f.IsLiteral && f.FieldType == typeof(string))
        .Select(f => (string)f.GetRawConstantValue()!);

    private static IEnumerable<string> Placeholders(string text) =>
        Placeholder.Matches(text).Select(m => m.Value).Order(StringComparer.Ordinal);
}
