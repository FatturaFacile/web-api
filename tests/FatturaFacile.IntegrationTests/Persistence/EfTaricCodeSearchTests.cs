// <copyright file="EfTaricCodeSearchTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Infrastructure.Catalog;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class EfTaricCodeSearchTests
{
    private static readonly EfTaricCodeSearch Search = new();

    [Theory]
    [InlineData("850440", new[] { "850440" })]
    [InlineData("8504", new[] { "850440", "850450" })]
    [InlineData("50440", new[] { "850440" })]
    [InlineData("converters", new[] { "850440" })]
    [InlineData("CONVERTERS", new[] { "850440" })]
    [InlineData("convertitori", new[] { "850440" })]
    [InlineData("perché", new[] { "850450" })]
    [InlineData("rate 50% off", new[] { "010110" })]
    [InlineData("50%", new[] { "010110" })]
    [InlineData("a_b", new[] { "010120" })]
    [InlineData("bang!", new[] { "010130" })]
    [InlineData("!%", new string[0])]
    [InlineData("nothing matches this", new string[0])]
    public async Task Search_MatchesTheCodeAndTheDescriptionsCaseInsensitively_AndEscapesWildcards(string text, string[] expected)
    {
        await using var db = await SeedAsync();

        var codes = await db.InTenantAsync(tenantId: null, (ctx, _) => Search.Search(ctx.CustomsTaricCodes, text).OrderBy(c => c.Code).Select(c => c.Code).ToListAsync());

        Assert.Equal(expected, codes);
    }

    [Fact]
    public async Task Search_ExcludesSoftDeletedCodes_AndComposesWithOtherPredicates()
    {
        await using var db = await SeedAsync();
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.CustomsTaricCodes.Remove(await ctx.CustomsTaricCodes.SingleAsync(c => c.Code == "850450"));
            await ctx.SaveChangesAsync();
        });

        var visible = await db.InTenantAsync(tenantId: null, (ctx, _) => Search.Search(ctx.CustomsTaricCodes, "8504").Select(c => c.Code).ToListAsync());
        var composed = await db.InTenantAsync(tenantId: null, (ctx, _) => Search.Search(ctx.CustomsTaricCodes.Where(c => c.Level == TaricCodeLevels.Hs6), "rate").OrderBy(c => c.Code).Select(c => c.Code).ToListAsync());

        Assert.Equal(["850440"], visible);
        Assert.Equal(["010110", "010140"], composed);
    }

    [Fact]
    public void Search_RejectsANullSourceAndBlankText()
    {
        Assert.Throws<ArgumentNullException>(() => Search.Search(null!, "x"));
        Assert.Throws<ArgumentNullException>(() => Search.Search(Array.Empty<CustomsTaricCode>().AsQueryable(), null!));
        Assert.Throws<ArgumentException>(() => Search.Search(Array.Empty<CustomsTaricCode>().AsQueryable(), " "));
    }

    private static async Task<SqliteTestDatabase> SeedAsync()
    {
        var db = await SqliteTestDatabase.CreateAsync();
        await db.InGlobalScopeAsync(async ctx =>
        {
            ctx.CustomsTaricCodes.AddRange(
                Row("850440", ("en", "Static converters"), ("it", "Convertitori statici")),
                Row("850450", ("it", "Perché no"), ("en", "Other")),
                Row("010110", ("en", "Rate 50% off")),
                Row("010120", ("en", "Pair A_B")),
                Row("010130", ("en", "Bang! mark")),
                Row("010140", ("en", "Rate 50X off"), ("it", "AxB")));
            await ctx.SaveChangesAsync();
        });
        return db;
    }

    private static CustomsTaricCode Row(string taricCode, params (string Locale, string Text)[] descriptions)
    {
        var row = new CustomsTaricCode(taricCode);
        row.Describe(descriptions.ToDictionary(d => d.Locale, d => (string?)d.Text, StringComparer.Ordinal));
        return row;
    }
}
