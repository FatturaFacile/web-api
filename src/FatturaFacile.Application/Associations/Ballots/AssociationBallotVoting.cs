// <copyright file="AssociationBallotVoting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Casts one vote per eligible person, by the person or by the holder of its proxy. The caller saves.</summary>
/// <param name="participants">The participants.</param>
/// <param name="voters">The voters.</param>
/// <param name="votes">The votes.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class AssociationBallotVoting(
    IRepository<AssociationMeetingParticipant> participants,
    IRepository<AssociationBallotVoter> voters,
    IRepository<AssociationBallotVote> votes,
    TimeProvider timeProvider)
{
    /// <summary>Casts the vote of a participant, or of the person it represents.</summary>
    /// <param name="ballot">The ballot.</param>
    /// <param name="caster">The person casting.</param>
    /// <param name="onBehalfOf">The represented participant.</param>
    /// <param name="choice">The choice.</param>
    /// <param name="channel">online or in_person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The ballot is not open or the person has already voted.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">The choice or the voter is not admitted.</exception>
    public Task CastAsync(AssociationBallot ballot, AssociationMeetingParticipant caster, Guid? onBehalfOf, string choice, string channel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ballot);
        ArgumentNullException.ThrowIfNull(caster);
        return CastCoreAsync(ballot, caster, onBehalfOf, choice, channel, cancellationToken);
    }

    private async Task CastCoreAsync(AssociationBallot ballot, AssociationMeetingParticipant caster, Guid? onBehalfOf, string choice, string channel, CancellationToken cancellationToken)
    {
        if (!string.Equals(ballot.Status, AssociationBallot.OpenStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.ballot_not_open", $"The {nameof(ballot)} is not open.");
        }

        if (!BallotMapping.Options(ballot).Contains(choice, StringComparer.Ordinal))
        {
            throw AssociationErrors.RuleViolation("association_governance.choice_invalid", $"The selected {nameof(choice)} is not valid for this {nameof(ballot)}.");
        }

        var voter = await ResolveVoterAsync(ballot, caster, onBehalfOf, cancellationToken).ConfigureAwait(false);
        if (await voters.AnyAsync(v => v.BallotId == ballot.Id && v.ParticipantId == voter.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AssociationErrors.Conflict("association_governance.already_voted", "A vote has already been recorded for this participant.");
        }

        await voters.AddAsync(
            new AssociationBallotVoter
            {
                BallotId = ballot.Id,
                ParticipantId = voter.Id,
                CastByParticipantId = ballot.IsSecret || caster.Id == voter.Id ? null : caster.Id,
                Channel = channel,
                VotedAt = ballot.IsSecret ? null : timeProvider.GetUtcNow().UtcDateTime,
            },
            cancellationToken).ConfigureAwait(false);
        await votes.AddAsync(
            new AssociationBallotVote { BallotId = ballot.Id, Choice = choice, ParticipantId = ballot.IsSecret ? null : voter.Id },
            cancellationToken).ConfigureAwait(false);
    }

    private async Task<AssociationMeetingParticipant> ResolveVoterAsync(
        AssociationBallot ballot,
        AssociationMeetingParticipant caster,
        Guid? onBehalfOf,
        CancellationToken cancellationToken)
    {
        if (onBehalfOf is null || onBehalfOf == caster.Id)
        {
            return !caster.IsEligibleVoter || caster.ProxyHolderId is not null
                ? throw AssociationErrors.RuleViolation("association_governance.not_eligible", $"You are not eligible to vote in this {nameof(ballot)}.")
                : caster;
        }

        var grantorList = await participants.ListAsync(
            p => p.MeetingId == ballot.MeetingId && p.Id == onBehalfOf.Value,
            cancellationToken).ConfigureAwait(false);
        var grantor = grantorList.Count > 0 ? grantorList[0] : null;
        return grantor is null || grantor.ProxyHolderId != caster.Id || !grantor.IsEligibleVoter
            ? throw AssociationErrors.RuleViolation("association_governance.not_eligible", "You are not eligible to vote on behalf of this participant.")
            : grantor;
    }
}
