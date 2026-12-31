// <copyright file="CreateBallotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Ballots;

/// <summary>Handles <see cref="CreateBallotCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="items">The agenda.</param>
/// <param name="ballots">The ballots.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateBallotCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingAgendaItem> items,
    IRepository<AssociationBallot> ballots,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateBallotCommand, BallotDto>
{
    private static readonly string[] DefaultOptions = ["yes", "no", "abstain"];

    /// <inheritdoc/>
    public Task<BallotDto> Handle(CreateBallotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BallotDto> HandleCoreAsync(CreateBallotCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        if (MeetingRules.IsIn(meeting.Status, MeetingRules.Closed, MeetingRules.Cancelled))
        {
            throw MeetingRules.Locked();
        }

        if (request.AgendaItemId is { } itemId
            && !await items.AnyAsync(i => i.Id == itemId && i.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("agenda_item_id", "The selected agenda_item_id does not exist.");
        }

        var rule = request.MajorityRule ?? "simple";
        var ballot = new AssociationBallot
        {
            MeetingId = meeting.Id,
            AgendaItemId = request.AgendaItemId,
            Question = request.Question!,
            OptionsJson = JsonSerializer.Serialize(request.Options ?? DefaultOptions),
            IsSecret = request.IsSecret == true,
            MajorityRule = rule,
            QualifiedPercent = string.Equals(rule, "qualified", StringComparison.Ordinal) ? request.QualifiedPercent : null,
        };
        await ballots.AddAsync(ballot, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return BallotMapping.ToDto(ballot, voters: 0, liveResults: null);
    }
}
