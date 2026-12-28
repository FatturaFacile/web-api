// <copyright file="CloseBallotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Handles <see cref="CloseBallotCommand"/>.</summary>
/// <param name="ballots">The ballots.</param>
/// <param name="tally">The tally.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseBallotCommandHandler(
    IRepository<AssociationBallot> ballots,
    AssociationBallotTally tally,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CloseBallotCommand, BallotDto>
{
    /// <inheritdoc/>
    public Task<BallotDto> Handle(CloseBallotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BallotDto> HandleCoreAsync(CloseBallotCommand request, CancellationToken cancellationToken)
    {

        var ballot = await ballots.GetByIdAsync(request.BallotId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Ballot not found.");
        if (!string.Equals(ballot.Status, AssociationBallot.OpenStatus, StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.ballot_not_open", "The ballot is not open.");
        }

        var results = await tally.TallyAsync(ballot, cancellationToken).ConfigureAwait(false);
        ballot.Status = AssociationBallot.ClosedStatus;
        ballot.ClosedAt = timeProvider.GetUtcNow().UtcDateTime;
        ballot.ResultsJson = JsonSerializer.Serialize(results);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return BallotMapping.ToDto(ballot, results.Voters, liveResults: null);
    }
}
