// <copyright file="CancelMeetingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="CancelMeetingCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelMeetingCommandHandler(AssociationCapabilityGate gate, IRepository<AssociationMeeting> meetings, IUnitOfWork unitOfWork)
    : IRequestHandler<CancelMeetingCommand, MeetingDto>
{
    /// <inheritdoc/>
    public Task<MeetingDto> Handle(CancelMeetingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MeetingDto> HandleCoreAsync(CancelMeetingCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.Id, cancellationToken).ConfigureAwait(false);
        MeetingRules.EnsureEditable(meeting);
        meeting.Status = MeetingRules.Cancelled;
        meetings.Update(meeting);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MeetingMapping.ToDto(meeting);
    }
}
