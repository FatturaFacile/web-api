// <copyright file="CreateMeetingMinutesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="CreateMeetingMinutesCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="minutes">The minutes.</param>
/// <param name="writer">Writes the draft text.</param>
/// <param name="protector">The field protection.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateMeetingMinutesCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMinutes> minutes,
    MeetingMinutesWriter writer,
    ISecretProtector protector,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CreateMeetingMinutesCommand, MinutesDto>
{
    /// <inheritdoc/>
    public Task<MinutesDto> Handle(CreateMeetingMinutesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MinutesDto> HandleCoreAsync(CreateMeetingMinutesCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        if (!MeetingRules.IsIn(meeting.Status, MeetingRules.Held, MeetingRules.Closed))
        {
            throw AssociationErrors.Conflict("association_governance.meeting_not_held", "The meeting is not in session.");
        }

        if (await minutes.AnyAsync(m => m.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false))
        {
            throw AssociationErrors.Conflict("association_governance.minutes_exist", "The minutes of this meeting already exist.");
        }

        var (title, body) = await writer.WriteAsync(meeting, cancellationToken).ConfigureAwait(false);
        var draft = new AssociationMinutes { MeetingId = meeting.Id, Title = title, BodyProtected = protector.Protect(body) };
        await minutes.AddAsync(draft, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new MinutesDto(draft.Id, draft.MeetingId, draft.Status, draft.Title, body, draft.Number, draft.ApprovedAt);
    }
}
