// <copyright file="RemoveAgendaItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="RemoveAgendaItemCommand"/>.</summary>
/// <param name="items">The agenda items.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RemoveAgendaItemCommandHandler(
    IRepository<AssociationMeetingAgendaItem> items,
    IRepository<AssociationMeeting> meetings,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RemoveAgendaItemCommand>
{
    /// <inheritdoc/>
    public Task Handle(RemoveAgendaItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(RemoveAgendaItemCommand request, CancellationToken cancellationToken)
    {

        var item = await items.GetByIdAsync(request.ItemId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Agenda item not found.");
        var meeting = await meetings.GetByIdAsync(item.MeetingId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Meeting not found.");
        if (meeting.Status is not ("draft" or "convened"))
        {
            throw AssociationErrors.Conflict("association_governance.meeting_locked", "The meeting can no longer be changed.");
        }

        if (item.ApplicationId is not null)
        {
            throw AssociationErrors.Conflict("association_governance.agenda_item_has_application", "An enrolment application stays on the agenda until it is decided.");
        }

        items.Remove(item);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
