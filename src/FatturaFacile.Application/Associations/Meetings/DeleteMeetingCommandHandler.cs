// <copyright file="DeleteMeetingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="DeleteMeetingCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="items">The agenda.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteMeetingCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingAgendaItem> items,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteMeetingCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteMeetingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteMeetingCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(meeting.Status, MeetingRules.Draft, StringComparison.Ordinal)
            || await items.AnyAsync(i => i.MeetingId == meeting.Id && i.ApplicationId != null, cancellationToken).ConfigureAwait(false))
        {
            throw MeetingRules.Locked();
        }

        meetings.Remove(meeting);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
