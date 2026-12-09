// <copyright file="AcademyContentSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Academy;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Seeds the shared Academy catalogue and contextual help (Laravel "AcademyLearningContentSeeder" and
/// "AcademyContextualHelpSeeder"). Rows are found by code, or by route and locale, and refreshed; tenant rows are never
/// touched.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class AcademyContentSeeder(ApplicationDbContext context) : IDataSeeder
{
    /// <summary>The embedded resource of the content.</summary>
    public const string ResourceName = "FatturaFacile.Infrastructure.Seeding.academy-content.json";

    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <inheritdoc/>
    public int Order => 65;

    /// <summary>Reads the bundled content.</summary>
    /// <returns>The content.</returns>
    /// <exception cref="InvalidOperationException">The resource is missing or empty.</exception>
    public static AcademySeedFile Read()
    {
        using var stream = typeof(AcademyContentSeeder).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidOperationException($"The embedded resource {ResourceName} is missing.");
        return JsonSerializer.Deserialize<AcademySeedFile>(stream, Options)
            ?? throw new InvalidOperationException($"The embedded resource {ResourceName} is empty.");
    }

    /// <inheritdoc/>
    public async Task SeedAsync(CancellationToken cancellationToken)
    {
        var content = Read();
        await SeedCatalogueAsync(content.Tracks, cancellationToken).ConfigureAwait(false);
        await SeedHelpAsync(content.HelpArticles, cancellationToken).ConfigureAwait(false);
        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task SeedCatalogueAsync(IReadOnlyList<AcademySeedTrack> tracks, CancellationToken cancellationToken)
    {
        var knownTracks = await context.Set<AcademyLearningTrack>()
            .IgnoreQueryFilters()
            .Where(t => t.TenantId == null && t.DeletedAt == null)
            .ToDictionaryAsync(t => t.Code, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);
        var knownMissions = await context.Set<InteractiveMission>()
            .IgnoreQueryFilters()
            .Where(m => m.TenantId == null && m.DeletedAt == null)
            .ToDictionaryAsync(m => m.Code, StringComparer.Ordinal, cancellationToken)
            .ConfigureAwait(false);

        foreach (var row in tracks)
        {
            if (!knownTracks.TryGetValue(row.Code, out var track))
            {
                track = new AcademyLearningTrack(row.Code);
                _ = context.Set<AcademyLearningTrack>().Add(track);
            }

            track.Describe(row.Difficulty, row.SortOrder, row.Translations);
            foreach (var item in row.Missions)
            {
                if (!knownMissions.TryGetValue(item.Code, out var mission))
                {
                    mission = new InteractiveMission(track.Id, item.Code);
                    _ = context.Set<InteractiveMission>().Add(mission);
                }

                mission.Place(track.Id, item.Sequence, item.Difficulty);
                mission.Reward(item.XpReward, item.BadgeCode, item.VerificationRule);
                mission.Describe(item.Translations, item.TourSteps);
            }
        }
    }

    private async Task SeedHelpAsync(IReadOnlyList<AcademySeedHelpArticle> articles, CancellationToken cancellationToken)
    {
        var known = await context.Set<ContextualHelpArticle>()
            .IgnoreQueryFilters()
            .Where(a => a.TenantId == null && a.DeletedAt == null)
            .ToDictionaryAsync(a => (a.RoutePattern, a.Locale), cancellationToken)
            .ConfigureAwait(false);

        foreach (var row in articles)
        {
            if (!known.TryGetValue((row.RoutePattern, row.Locale), out var article))
            {
                article = new ContextualHelpArticle(row.RoutePattern, row.Locale);
                _ = context.Set<ContextualHelpArticle>().Add(article);
            }

            article.Write(row.Title, row.BodyMarkdown, row.FieldTooltips);
        }
    }
}
