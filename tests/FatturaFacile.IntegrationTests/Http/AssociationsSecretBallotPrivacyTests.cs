// <copyright file="AssociationsSecretBallotPrivacyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The rows of a secret ballot cannot tie a voter to a choice.</summary>
/// <param name="factory">The API factory.</param>
public sealed class AssociationsSecretBallotPrivacyTests(AssociationsFactory factory) : IClassFixture<AssociationsFactory>
{
    /// <summary>Voter and vote rows get random identifiers, no time and no author.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SecretVote_LeavesNoOrderAndNoTime()
    {
        var seed = await factory.SeedGovernanceAsync();
        using var area = factory.CreateHttpsClient();
        area.DefaultRequestHeaders.Add("X-Area-Token", seed.Base.AreaToken);
        area.DefaultRequestHeaders.Add("Idempotency-Key", Guid.NewGuid().ToString());

        using var cast = await area.PostAsJsonAsync($"/api/v1/association-area/ballots/{seed.SecretBallotId}/vote", new { choice = "yes" });
        Assert.True(cast.IsSuccessStatusCode, await cast.Content.ReadAsStringAsync());

        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var voter = await db.Set<AssociationBallotVoter>().IgnoreQueryFilters().SingleAsync(v => v.BallotId == seed.SecretBallotId);
        var vote = await db.Set<AssociationBallotVote>().IgnoreQueryFilters().SingleAsync(v => v.BallotId == seed.SecretBallotId);

        Assert.All(new[] { voter.Id, vote.Id }, id => Assert.Equal(4, id.Version));
        Assert.Null(voter.VotedAt);
        Assert.Null(voter.CreatedAt);
        Assert.Null(voter.CreatedBy);
        Assert.Null(voter.UpdatedAt);
        Assert.Null(vote.CreatedAt);
        Assert.Null(vote.CreatedBy);
        Assert.Null(vote.UpdatedAt);
        Assert.Null(vote.ParticipantId);
        Assert.False(await db.Set<IdempotencyRecord>().IgnoreQueryFilters().AnyAsync(r => r.Path.EndsWith("/vote")));
    }
}
