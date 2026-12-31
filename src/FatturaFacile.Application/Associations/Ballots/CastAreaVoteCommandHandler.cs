// <copyright file="CastAreaVoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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
/// <param name="voting">The voting rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CastAreaVoteCommandHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationBallot> ballots,
    IRepository<AssociationMeetingParticipant> participants,
    AssociationBallotVoting voting,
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

        await voting.CastAsync(ballot, caster, request.OnBehalfOf, request.Choice, "online", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return new CastAreaVoteResultDto(Recorded: true);
    }
}
