// <copyright file="AcademyContentSeederTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Academy;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Persistence;

public sealed class AcademyContentSeederTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Content_IsSeededInEveryLanguageAndSeedingAgainChangesNothing()
    {
        using var client = factory.CreateHttpsClient();
        var file = AcademyContentSeeder.Read();

        var (tracks, missions, help, rule) = await factory.InGlobalScopeAsync(async context =>
        {
            await new AcademyContentSeeder(context).SeedAsync(CancellationToken.None);
            return (
                await context.Set<AcademyLearningTrack>().IgnoreQueryFilters().CountAsync(),
                await context.Set<InteractiveMission>().IgnoreQueryFilters().CountAsync(),
                await context.Set<ContextualHelpArticle>().IgnoreQueryFilters().CountAsync(),
                (await context.Set<InteractiveMission>().IgnoreQueryFilters().SingleAsync(m => m.Code == "ch-post-first-journal")).VerificationRuleJson);
        });

        Assert.Equal((5, 15, 60), (tracks, missions, help));
        Assert.Equal(new VerificationRule("general_ledger.journal.posted", string.Empty, true), rule);
        Assert.All(file.Tracks, track => Assert.All(AcademyLocales.All, locale => Assert.True(track.Translations.ContainsKey(locale))));
        Assert.All(file.HelpArticles.GroupBy(a => a.RoutePattern, StringComparer.Ordinal), route => Assert.Equal(5, route.Count()));
    }
}
