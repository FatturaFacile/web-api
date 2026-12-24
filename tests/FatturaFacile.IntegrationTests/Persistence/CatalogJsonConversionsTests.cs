// <copyright file="CatalogJsonConversionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class CatalogJsonConversionsTests
{
    private static readonly TaricMeasure Duty = new("Third country duty", "1011", 2.5m, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), "Reg 2658/87");

    [Fact]
    public void Converter_WritesSnakeCaseKeys_AndReadsThemBack()
    {
        var toProvider = CatalogJsonConversions.TaricMeasuresConverter.ConvertToProviderExpression.Compile();
        var fromProvider = CatalogJsonConversions.TaricMeasuresConverter.ConvertFromProviderExpression.Compile();

        var json = toProvider([Duty, new TaricMeasure("Quota")]);
        var back = fromProvider(json);

        Assert.Contains("\"geographical_area\":\"1011\"", json, StringComparison.Ordinal);
        Assert.Contains("\"rate_percent\":2.5", json, StringComparison.Ordinal);
        Assert.Contains("\"valid_from\":\"2026-01-01\"", json, StringComparison.Ordinal);
        Assert.Contains("\"legal_base\":\"Reg 2658/87\"", json, StringComparison.Ordinal);
        Assert.Equal([Duty, new TaricMeasure("Quota")], back);
    }

    [Fact]
    public void Converter_WritesAnEmptyListAsAnEmptyArray()
    {
        var toProvider = CatalogJsonConversions.TaricMeasuresConverter.ConvertToProviderExpression.Compile();

        Assert.Equal("[]", toProvider([]));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("null")]
    [InlineData("[]")]
    public void Converter_ReadsBlankNullAndEmptyJsonAsNoMeasures(string json)
    {
        var fromProvider = CatalogJsonConversions.TaricMeasuresConverter.ConvertFromProviderExpression.Compile();

        Assert.Empty(fromProvider(json));
    }

    [Fact]
    public void Comparer_ComparesTheMeasuresByValue()
    {
        var comparer = CatalogJsonConversions.TaricMeasuresComparer;
        List<TaricMeasure> left = [Duty, new TaricMeasure("Quota")];
        List<TaricMeasure> same = [Duty, new TaricMeasure("Quota")];
        List<TaricMeasure> reordered = [new TaricMeasure("Quota"), Duty];
        List<TaricMeasure> changed = [Duty with { RatePercent = 3m }, new TaricMeasure("Quota")];
        List<TaricMeasure> shorter = [Duty];

        Assert.True(comparer.Equals(left, same));
        Assert.False(comparer.Equals(left, reordered));
        Assert.False(comparer.Equals(left, changed));
        Assert.False(comparer.Equals(left, shorter));
        Assert.Equal(comparer.GetHashCode(left), comparer.GetHashCode(same));
        Assert.NotEqual(comparer.GetHashCode(left), comparer.GetHashCode(changed));
    }

    [Fact]
    public void Comparer_SnapshotsACopyThatIsNotAffectedByLaterChanges()
    {
        var comparer = CatalogJsonConversions.TaricMeasuresComparer;
        List<TaricMeasure> source = [Duty];

        var snapshot = comparer.Snapshot(source);
        source.Add(new TaricMeasure("Quota"));

        Assert.NotSame(source, snapshot);
        Assert.Single(snapshot);
        Assert.False(comparer.Equals(source, snapshot));
    }

    [Fact]
    public async Task TheMeasuresOfACode_AreStoredAsSnakeCaseJsonAndRoundTrip()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var id = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var code = new CustomsTaricCode("850440");
            code.Describe(new Dictionary<string, string?>(StringComparer.Ordinal) { ["en"] = "Converters" });
            code.SetMeasures([Duty]);
            ctx.CustomsTaricCodes.Add(code);
            await ctx.SaveChangesAsync();
            id = code.Id;
        });

        var stored = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.Database.SqlQueryRaw<string>("SELECT measures_json AS Value FROM customs_taric_codes WHERE code = '850440'").SingleAsync());
        var loaded = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.CustomsTaricCodes.SingleAsync(c => c.Id == id));

        Assert.Contains("\"rate_percent\":2.5", stored, StringComparison.Ordinal);
        Assert.Equal([Duty], loaded.Measures);
        Assert.Equal("Converters", loaded.Description["en"]);
    }

    [Fact]
    public async Task ChangesToTheMeasuresInPlace_AreDetectedAndPersisted()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();
        var id = Guid.Empty;
        await db.InGlobalScopeAsync(async ctx =>
        {
            var code = new CustomsTaricCode("850441");
            code.SetMeasures([Duty]);
            ctx.CustomsTaricCodes.Add(code);
            await ctx.SaveChangesAsync();
            id = code.Id;
        });

        await db.InGlobalScopeAsync(async ctx =>
        {
            var code = await ctx.CustomsTaricCodes.SingleAsync(c => c.Id == id);
            code.SetMeasures([Duty with { RatePercent = 7.5m }, new TaricMeasure("Quota", "CH")]);
            Assert.Equal(1, await ctx.SaveChangesAsync());
        });
        await db.InGlobalScopeAsync(async ctx =>
        {
            var code = await ctx.CustomsTaricCodes.SingleAsync(c => c.Id == id);
            code.SetMeasures(code.Measures.ToList());
            Assert.Equal(0, await ctx.SaveChangesAsync());
        });
        var loaded = await db.InTenantAsync(tenantId: null, (ctx, _) => ctx.CustomsTaricCodes.SingleAsync(c => c.Id == id));

        Assert.Equal([Duty with { RatePercent = 7.5m }, new TaricMeasure("Quota", "CH")], loaded.Measures);
    }
}
