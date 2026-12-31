// <copyright file="OpenBallotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Handles <see cref="OpenBallotCommand"/>.</summary>
/// <param name="ballots">The ballots.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OpenBallotCommandHandler(
    IRepository<AssociationBallot> ballots,
    IRepository<AssociationMeeting> meetings,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<OpenBallotCommand, BallotDto>
{
    /// <inheritdoc/>
    public Task<BallotDto> Handle(OpenBallotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BallotDto> HandleCoreAsync(OpenBallotCommand request, CancellationToken cancellationToken)
    {

        var ballot = await ballots.GetByIdAsync(request.BallotId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Ballot not found.");
        if (!string.Equals(ballot.Status, AssociationBallot.DraftStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.ballot_not_draft", "The ballot has already been opened.");
        }

        var meeting = await meetings.GetByIdAsync(ballot.MeetingId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Meeting not found.");
        if (!string.Equals(meeting.Status, "held", StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.meeting_not_held", "The meeting is not in session.");
        }

        ballot.Status = AssociationBallot.OpenStatus;
        ballot.OpenedAt = timeProvider.GetUtcNow().UtcDateTime;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return BallotMapping.ToDto(ballot, voters: 0, liveResults: null);
    }
}
