// <copyright file="RecordBallotVoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Handles <see cref="RecordBallotVoteCommand"/>.</summary>
/// <param name="ballots">The ballots.</param>
/// <param name="participants">The participants.</param>
/// <param name="voting">The voting rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordBallotVoteCommandHandler(
    IRepository<AssociationBallot> ballots,
    IRepository<AssociationMeetingParticipant> participants,
    AssociationBallotVoting voting,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordBallotVoteCommand, CastAreaVoteResultDto>
{
    /// <inheritdoc/>
    public Task<CastAreaVoteResultDto> Handle(RecordBallotVoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CastAreaVoteResultDto> HandleCoreAsync(RecordBallotVoteCommand request, CancellationToken cancellationToken)
    {

        var ballot = await ballots.GetByIdAsync(request.BallotId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Ballot not found.");
        if (ballot.IsSecret)
        {
            throw AssociationErrors.RuleViolation("association_governance.secret_needs_voter", "In a secret ballot only the person votes, from the member area.");
        }

        var found = await participants.ListAsync(p => p.MeetingId == ballot.MeetingId && p.Id == request.ParticipantId, cancellationToken).ConfigureAwait(false);
        var caster = (found.Count > 0 ? found[0] : null)
            ?? throw AssociationErrors.NotFound("Participant not found.");
        await voting.CastAsync(ballot, caster, request.OnBehalfOf, request.Choice, "in_person", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new CastAreaVoteResultDto(Recorded: true);
    }
}
