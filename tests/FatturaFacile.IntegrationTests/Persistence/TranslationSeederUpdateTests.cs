// <copyright file="TranslationSeederUpdateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

/// <summary>What the translation seeder does to texts that already exist.</summary>
public sealed class TranslationSeederUpdateTests
{
    private const string Group = "problems";
    private const string Key = "tool_unknown";
    private const string Locale = "en";
    private const string Seeded = "Unknown tool.";

    /// <summary>A stored text that nobody edited follows the seed.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task UneditedText_IsBroughtUpToDate()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(async context =>
        {
            var row = await FindAsync(context);
            row.ChangeValue("Outdated");
            _ = await context.SaveChangesAsync();
            await SeedAsync(context);
        });

        await db.InGlobalScopeAsync(async context => Assert.Equal(Seeded, (await FindAsync(context)).Value));
    }

    /// <summary>A text edited by a user is kept.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task TextEditedByAUser_IsKept()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        db.CurrentUser.UserId = Guid.CreateVersion7();
        await db.InGlobalScopeAsync(async context =>
        {
            var row = await FindAsync(context);
            row.ChangeValue("Our own wording");
            _ = await context.SaveChangesAsync();
        });
        db.CurrentUser.UserId = null;
        await db.InGlobalScopeAsync(SeedAsync);

        await db.InGlobalScopeAsync(async context => Assert.Equal("Our own wording", (await FindAsync(context)).Value));
    }

    /// <summary>A locked text is kept, and seeding twice adds nothing.</summary>
    /// <returns>A task that completes when the checks pass.</returns>
    [Fact]
    public async Task LockedText_IsKept_AndSeedingAgainAddsNothing()
    {
        await using var db = await SqliteTestDatabase.CreateAsync();

        await db.InGlobalScopeAsync(async context =>
        {
            var row = await FindAsync(context);
            row.ChangeValue("Fixed wording");
            row.SetLocked(true);
            _ = await context.SaveChangesAsync();
            var before = await context.Translations.IgnoreQueryFilters().CountAsync();
            await SeedAsync(context);
            Assert.Equal(before, await context.Translations.IgnoreQueryFilters().CountAsync());
        });

        await db.InGlobalScopeAsync(async context => Assert.Equal("Fixed wording", (await FindAsync(context)).Value));
    }

    private static Task<TranslationEntry> FindAsync(ApplicationDbContext context) => context.Translations
        .IgnoreQueryFilters()
        .SingleAsync(t => t.TenantId == null && t.Locale == Locale && t.Group == Group && t.Key == Key);

    private static Task SeedAsync(ApplicationDbContext context) => new TranslationSeeder(context).SeedAsync(CancellationToken.None);
}
