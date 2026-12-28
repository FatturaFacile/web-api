// <copyright file="AssociationBallotTally.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Counts the votes of a ballot under its majority rule.</summary>
/// <param name="votes">The votes.</param>
/// <param name="voters">The voters.</param>
/// <param name="participants">The participants.</param>
public sealed class AssociationBallotTally(
    IRepository<AssociationBallotVote> votes,
    IRepository<AssociationBallotVoter> voters,
    IRepository<AssociationMeetingParticipant> participants)
{
    /// <summary>Tallies a ballot; a secret ballot never tells who chose what.</summary>
    /// <param name="ballot">The ballot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tally.</returns>
    public Task<BallotTallyDto> TallyAsync(AssociationBallot ballot, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ballot);
        return TallyCoreAsync(ballot, cancellationToken);
    }

    private async Task<BallotTallyDto> TallyCoreAsync(AssociationBallot ballot, CancellationToken cancellationToken)
    {
        var options = BallotMapping.Options(ballot);
        var rows = await votes.ListAsync(v => v.BallotId == ballot.Id, cancellationToken).ConfigureAwait(false);
        var counts = options.ToDictionary(o => o, o => rows.Count(r => string.Equals(r.Choice, o, StringComparison.Ordinal)), StringComparer.Ordinal);
        var eligible = await participants.CountAsync(p => p.MeetingId == ballot.MeetingId && p.IsEligibleVoter, cancellationToken).ConfigureAwait(false);
        var voted = await voters.CountAsync(v => v.BallotId == ballot.Id, cancellationToken).ConfigureAwait(false);
        var yes = counts.GetValueOrDefault("yes");
        var no = counts.GetValueOrDefault("no");
        var passed = ballot.MajorityRule switch
        {
            "absolute" => yes * 2 > voted,
            "qualified" => yes > 0 && yes * 100m >= eligible * (ballot.QualifiedPercent ?? 0m),
            _ => yes > no,
        };
        var outcome = passed ? "approved" : "rejected";
        if (!options.Contains("yes", StringComparer.Ordinal))
        {
            outcome = "counted";
        }

        IReadOnlyList<BallotVoteByPersonDto>? byPerson = ballot.IsSecret
            ? null
            : [.. rows.OrderBy(r => r.ParticipantId).Select(r => new BallotVoteByPersonDto(r.ParticipantId, r.Choice))];
        return new BallotTallyDto(eligible, voted, counts, outcome, byPerson);
    }
}
