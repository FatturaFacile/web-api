// <copyright file="ListAreaBallotsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>
/// Handles <see cref="ListAreaBallotsQuery"/>.
/// </summary>
/// <param name="areaTokens">The area token service.</param>
/// <param name="participants">The meeting participant repository.</param>
/// <param name="ballots">The ballot repository.</param>
/// <param name="voters">The ballot voter repository.</param>
public sealed class ListAreaBallotsQueryHandler(
    AssociationAreaTokenService areaTokens,
    IRepository<AssociationMeetingParticipant> participants,
    IRepository<AssociationBallot> ballots,
    IRepository<AssociationBallotVoter> voters)
    : IRequestHandler<ListAreaBallotsQuery, IReadOnlyList<AreaBallotDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AreaBallotDto>> Handle(ListAreaBallotsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AreaBallotDto>> HandleCoreAsync(ListAreaBallotsQuery request, CancellationToken cancellationToken)
    {
        var access = await areaTokens.ResolveAccessAsync(request.AreaToken, isUnsafeMethod: false, cancellationToken).ConfigureAwait(false);
        if (access.Self is null)
        {
            return [];
        }

        var myParticipants = await participants.ListAsync(p => p.MemberId == access.Self.Id, cancellationToken).ConfigureAwait(false);
        if (myParticipants.Count == 0)
        {
            return [];
        }

        List<AreaBallotDto> result = [];
        foreach (var participant in myParticipants)
        {
            var represented = await participants.ListAsync(p => p.ProxyHolderId == participant.Id, cancellationToken).ConfigureAwait(false);
            var representedIds = represented.Select(r => r.Id).ToList();

            var openBallots = await ballots.ListAsync(
                b => b.MeetingId == participant.MeetingId && b.Status == AssociationBallot.OpenStatus,
                cancellationToken).ConfigureAwait(false);

            foreach (var ballot in openBallots)
            {
                var done = await voters.ListAsync(v => v.BallotId == ballot.Id, cancellationToken).ConfigureAwait(false);
                var doneIds = done.Select(v => v.ParticipantId).ToHashSet();

                var canVoteSelf = participant.IsEligibleVoter
                    && participant.ProxyHolderId is null
                    && !doneIds.Contains(participant.Id);

                var canVoteFor = representedIds.Where(id => !doneIds.Contains(id)).ToList();
                var options = JsonSerializer.Deserialize<List<string>>(ballot.OptionsJson) ?? [];

                result.Add(new AreaBallotDto(
                    ballot.Id,
                    ballot.MeetingId,
                    ballot.Question,
                    options,
                    ballot.IsSecret,
                    canVoteSelf,
                    canVoteFor));
            }
        }

        return result;
    }
}
