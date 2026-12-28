// <copyright file="GetBallotQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Handles <see cref="GetBallotQuery"/>.</summary>
/// <param name="ballots">The ballots.</param>
/// <param name="voters">The voters.</param>
/// <param name="tally">The tally.</param>
public sealed class GetBallotQueryHandler(
    IRepository<AssociationBallot> ballots,
    IRepository<AssociationBallotVoter> voters,
    AssociationBallotTally tally)
    : IRequestHandler<GetBallotQuery, BallotDto>
{
    /// <inheritdoc/>
    public Task<BallotDto> Handle(GetBallotQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BallotDto> HandleCoreAsync(GetBallotQuery request, CancellationToken cancellationToken)
    {

        var ballot = await ballots.GetByIdAsync(request.BallotId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Ballot not found.");
        var count = await voters.CountAsync(v => v.BallotId == ballot.Id, cancellationToken).ConfigureAwait(false);
        var live = ballot.IsSecret || string.Equals(ballot.Status, AssociationBallot.ClosedStatus, StringComparison.Ordinal)
            ? null
            : await tally.TallyAsync(ballot, cancellationToken).ConfigureAwait(false);
        return BallotMapping.ToDto(ballot, count, live);
    }
}
