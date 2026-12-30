// <copyright file="DecideAgendaItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="DecideAgendaItemCommand"/>.</summary>
/// <param name="items">The agenda items.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="decider">Applies the decision to the application.</param>
/// <param name="areaLinks">Sends the member area link.</param>
/// <param name="currentUser">The acting user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DecideAgendaItemCommandHandler(
    IRepository<AssociationMeetingAgendaItem> items,
    IRepository<AssociationMeeting> meetings,
    AssociationApplicationDecider decider,
    AssociationAreaLinkSender areaLinks,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DecideAgendaItemCommand, AgendaItemDto>
{
    /// <inheritdoc/>
    public Task<AgendaItemDto> Handle(DecideAgendaItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AgendaItemDto> HandleCoreAsync(DecideAgendaItemCommand request, CancellationToken cancellationToken)
    {

        var item = await items.GetByIdAsync(request.ItemId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Agenda item not found.");
        if (item.ApplicationId is not { } applicationId)
        {
            throw AssociationErrors.RuleViolation("association_governance.agenda_item_without_application", "This point is not about an enrolment application.");
        }

        var meeting = await meetings.GetByIdAsync(item.MeetingId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Meeting not found.");
        if (!string.Equals(meeting.Status, "held", StringComparison.Ordinal))
        {
            throw AssociationErrors.Conflict("association_governance.meeting_not_held", "The meeting is not in session.");
        }

        if (item.Decision is not null)
        {
            throw AssociationErrors.Conflict("associations.application_already_decided", "This application has already been decided.");
        }

        var approved = request.Approved == true;
        AssociationMember? welcomed;
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            welcomed = await decider.DecideAsync(applicationId, approved, currentUser.UserId, $"meeting:{meeting.Id}", request.Notes, cancellationToken).ConfigureAwait(false);
            item.Decision = approved ? AssociationEnrolmentApplication.ApprovedStatus : AssociationEnrolmentApplication.RejectedStatus;
            item.DecisionNotes = request.Notes;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        if (welcomed is not null)
        {
            await areaLinks.SendAsync(welcomed, cancellationToken).ConfigureAwait(false);
        }

        return new AgendaItemDto(item.Id, item.MeetingId, item.Position, item.Title, item.Description, item.ApplicationId, item.Decision, item.DecisionNotes);
    }
}
