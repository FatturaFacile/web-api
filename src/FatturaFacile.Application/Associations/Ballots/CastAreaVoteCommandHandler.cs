// <copyright file="CastAreaVoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>
/// Handles <see cref="CastAreaVoteCommand"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="ballots">The ballot repository.</param>
/// <param name="participants">The meeting participant repository.</param>
/// <param name="voters">The ballot voter repository.</param>
/// <param name="votes">The ballot vote repository.</param>
/// <param name="timeProvider">The time provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CastAreaVoteCommandHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationBallot> ballots,
    IRepository<AssociationMeetingParticipant> participants,
    IRepository<AssociationBallotVoter> voters,
    IRepository<AssociationBallotVote> votes,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CastAreaVoteCommand, CastAreaVoteResultDto>
{
    /// <inheritdoc/>
    public Task<CastAreaVoteResultDto> Handle(CastAreaVoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CastAreaVoteResultDto> HandleCoreAsync(CastAreaVoteCommand request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: true, cancellationToken).ConfigureAwait(false);
        var ballot = await ballots.GetByIdAsync(request.BallotId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Ballot not found.");

        if (access.Self is null)
        {
            throw AssociationErrors.RuleViolation("association_governance.not_eligible", "You are not eligible to vote in this ballot.");
        }

        var casterList = await participants.ListAsync(
            p => p.MeetingId == ballot.MeetingId && p.MemberId == access.Self.Id,
            cancellationToken).ConfigureAwait(false);
        var caster = (casterList.Count > 0 ? casterList[0] : null)
            ?? throw AssociationErrors.RuleViolation("association_governance.not_eligible", "You are not eligible to vote in this ballot.");

        if (!string.Equals(ballot.Status, AssociationBallot.OpenStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.ballot_not_open", "The ballot is not open.");
        }

        var allowedOptions = JsonSerializer.Deserialize<List<string>>(ballot.OptionsJson) ?? [];
        if (!allowedOptions.Contains(request.Choice, StringComparer.Ordinal))
        {
            throw AssociationErrors.RuleViolation("association_governance.choice_invalid", "The selected choice is not valid for this ballot.");
        }

        var voter = await ResolveVoterAsync(ballot, caster, request.OnBehalfOf, cancellationToken).ConfigureAwait(false);

        var alreadyVoted = await voters.AnyAsync(
            v => v.BallotId == ballot.Id && v.ParticipantId == voter.Id,
            cancellationToken).ConfigureAwait(false);
        if (alreadyVoted)
        {
            throw AssociationErrors.Conflict("association_governance.already_voted", "A vote has already been recorded for this participant.");
        }

        var now = timeProvider.GetUtcNow().UtcDateTime;
        var voterRow = new AssociationBallotVoter
        {
            BallotId = ballot.Id,
            ParticipantId = voter.Id,
            CastByParticipantId = ballot.IsSecret || caster.Id == voter.Id ? null : caster.Id,
            Channel = "online",
            VotedAt = ballot.IsSecret ? null : now,
        };
        var voteRow = new AssociationBallotVote
        {
            BallotId = ballot.Id,
            Choice = request.Choice,
            ParticipantId = ballot.IsSecret ? null : voter.Id,
        };

        await voters.AddAsync(voterRow, cancellationToken).ConfigureAwait(false);
        await votes.AddAsync(voteRow, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new CastAreaVoteResultDto(Recorded: true);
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
