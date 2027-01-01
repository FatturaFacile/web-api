// <copyright file="TranslatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ValueObjects;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.Infrastructure.Translations;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class TranslatorTests
{
    [Fact]
    public void FallbackChain_PutsTheLanguageSiblingsThenEnglish()
    {
        var chain = EfTranslator.FallbackChain(LocaleCode.ItalianSwitzerland);
        var english = EfTranslator.FallbackChain(LocaleCode.English);

        Assert.Equal(["it-CH", "it-IT", "en"], chain.Select(l => l.Value));
        Assert.Equal(["en"], english.Select(l => l.Value));
        Assert.Throws<ArgumentNullException>(() => EfTranslator.FallbackChain(null!));
    }

    [Fact]
    public void ReplacePlaceholders_ReplacesLongestNamesFirst()
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = "A", ["codes"] = "B", ["none"] = null };

        Assert.Equal("A B -", EfTranslator.ReplacePlaceholders(":code :codes -:none", parameters));
        Assert.Equal("text", EfTranslator.ReplacePlaceholders("text", parameters: null));
        Assert.Equal("text", EfTranslator.ReplacePlaceholders("text", new Dictionary<string, object?>(StringComparer.Ordinal)));
        Assert.Throws<ArgumentNullException>(() => EfTranslator.ReplacePlaceholders(null!, parameters));
    }

    /// <summary>Single brace placeholders are filled; double brace ones are left to the caller.</summary>
    [Fact]
    public void ReplacePlaceholders_FillsSingleBracesOnly()
    {
        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = "A" };

        Assert.Equal("A/A", EfTranslator.ReplacePlaceholders("{code}/:code", parameters));
        Assert.Equal("{{code}}", EfTranslator.ReplacePlaceholders("{{code}}", parameters));
    }

    [Fact]
    public async Task Translate_UsesTenantOverridesFallbacksAndPlaceholders()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var tenant = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            tenant = (await TestData.AddTenantAsync(ctx)).Id;
            var custom = new TranslationEntry(LocaleCode.ItalianSwitzerland, "problems", "not_found", "Non c'è");
            custom.AssignTenant(tenant);
            ctx.Translations.Add(custom);
            ctx.Translations.Add(new TranslationEntry(LocaleCode.English, "app", "only_english", "Only English"));
            ctx.Translations.Add(new TranslationEntry(LocaleCode.English, "nogroupkey", "x", "y"));
            await ctx.SaveChangesAsync();
        });

        var (overridden, global, fallback, withParameters, missing, ungrouped) = await db.InTenantAsync(tenant, async (_, sp) =>
        {
            var translator = sp.GetRequiredService<ITranslator>();
            return (
                await translator.TranslateAsync("problems.not_found", LocaleCode.ItalianSwitzerland),
                await translator.TranslateAsync("problems.not_found", LocaleCode.GermanSwitzerland),
                await translator.TranslateAsync("app.only_english", LocaleCode.FrenchSwitzerland),
                await translator.TranslateAsync("problems.company_code_taken", LocaleCode.English, new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = "ACME" }),
                await translator.TranslateAsync("problems.does_not_exist", LocaleCode.English),
                await translator.TranslateAsync("nodot", LocaleCode.English));
        });

        Assert.Equal("Non c'è", overridden);
        Assert.NotNull(global);
        Assert.Equal("Only English", fallback);
        Assert.Contains("ACME", withParameters, StringComparison.Ordinal);
        Assert.Null(missing);
        Assert.Null(ungrouped);
    }

    [Fact]
    public async Task Translate_WithoutLocale_UsesTheCurrentUiCulture()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var previous = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = new CultureInfo("fr-CH");
        try
        {
            var text = await db.InTenantAsync(tenantId: null, (_, sp) => sp.GetRequiredService<ITranslator>().TranslateAsync("http.status_404"));
            var bundle = await db.InTenantAsync(tenantId: null, async (_, sp) =>
            {
                var translator = sp.GetRequiredService<ITranslator>();
                var first = await translator.GetBundleAsync(LocaleCode.FrenchSwitzerland);
                var cached = await translator.GetBundleAsync(LocaleCode.FrenchSwitzerland);
                Assert.Same(first, cached);
                return first;
            });

            Assert.Equal(bundle["http.status_404"], text);
            await Assert.ThrowsAsync<ArgumentException>(() => db.InTenantAsync(tenantId: null, (_, sp) => sp.GetRequiredService<ITranslator>().TranslateAsync(" ")));
            await Assert.ThrowsAsync<ArgumentNullException>(() => db.InTenantAsync(tenantId: null, (_, sp) => sp.GetRequiredService<ITranslator>().GetBundleAsync(null!)));
        }
        finally
        {
            CultureInfo.CurrentUICulture = previous;
        }
    }

    [Fact]
    public async Task GetBundle_ServesTheBuiltInFrontendDictionaryBelowTheDatabaseRows()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var (key, expected) = FrontendTranslationCatalog.Entries(LocaleCode.GermanSwitzerland).First();
        var group = key[..key.IndexOf('.', StringComparison.Ordinal)];
        await db.InGlobalScopeAsync(async ctx =>
        {
            // The seeded row of this key goes first: the new one must be the only database row of the key
            var name = key[(group.Length + 1)..];
            _ = await ctx.Translations.Where(t => t.Group == group && t.Key == name).ExecuteDeleteAsync();
            ctx.Translations.Add(new TranslationEntry(LocaleCode.English, group, name, "English row"));
            await ctx.SaveChangesAsync();
        });

        var (german, english, grouped) = await db.InTenantAsync(tenantId: null, async (_, sp) =>
        {
            var translator = sp.GetRequiredService<ITranslator>();
            return (
                await translator.GetBundleAsync(LocaleCode.GermanSwitzerland),
                await translator.GetBundleAsync(LocaleCode.English, group),
                await translator.GetBundleAsync(LocaleCode.FrenchSwitzerland, group));
        });

        Assert.Equal(expected, german[key]);
        Assert.Equal("English row", english[key]);
        Assert.All(grouped.Keys, k => Assert.StartsWith(group + ".", k, StringComparison.Ordinal));
        Assert.True(german.Count > 70000);
    }
}
