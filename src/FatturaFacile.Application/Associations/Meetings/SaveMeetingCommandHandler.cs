// <copyright file="SaveMeetingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="SaveMeetingCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveMeetingCommandHandler(AssociationCapabilityGate gate, IRepository<AssociationMeeting> meetings, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveMeetingCommand, MeetingDto>
{
    /// <inheritdoc/>
    public Task<MeetingDto> Handle(SaveMeetingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateTime? AsUtc(DateTime? value) => value switch
    {
        null => null,
        { Kind: DateTimeKind.Unspecified } moment => DateTime.SpecifyKind(moment, DateTimeKind.Utc),
        { } moment => moment.ToUniversalTime(),
    };

    private static void Apply(AssociationMeeting meeting, MeetingFields fields)
    {
        if (fields.Has(nameof(MeetingFields.Body)))
        {
            meeting.Body = fields.Body!;
        }

        if (fields.Has(nameof(MeetingFields.Title)))
        {
            meeting.Title = fields.Title!;
        }

        if (fields.Has(nameof(MeetingFields.BodyName)))
        {
            meeting.BodyName = fields.BodyName;
        }

        if (fields.Has(nameof(MeetingFields.Subject)))
        {
            meeting.Subject = fields.Subject;
        }

        if (fields.Has(nameof(MeetingFields.Location)))
        {
            meeting.Location = fields.Location;
        }

        if (fields.Has(nameof(MeetingFields.OnlineUrl)))
        {
            meeting.OnlineUrl = fields.OnlineUrl;
        }

        ApplyCalls(meeting, fields);
    }

    private static void ApplyCalls(AssociationMeeting meeting, MeetingFields fields)
    {
        if (fields.Has(nameof(MeetingFields.ScheduledAt)))
        {
            meeting.ScheduledAt = AsUtc(fields.ScheduledAt);
        }

        if (fields.Has(nameof(MeetingFields.SecondCallAt)))
        {
            meeting.SecondCallAt = AsUtc(fields.SecondCallAt);
        }

        if (fields.Has(nameof(MeetingFields.FirstCallQuorumPercent)))
        {
            meeting.FirstCallQuorumPercent = fields.FirstCallQuorumPercent;
        }

        if (fields.Has(nameof(MeetingFields.SecondCallQuorumPercent)))
        {
            meeting.SecondCallQuorumPercent = fields.SecondCallQuorumPercent;
        }

        if (fields.Has(nameof(MeetingFields.ProxiesAllowed)))
        {
            meeting.ProxiesAllowed = fields.ProxiesAllowed!.Value;
        }
    }

    private async Task<MeetingDto> HandleCoreAsync(SaveMeetingCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = request.Id is { } id
            ? await MeetingRules.RequireAsync(meetings, id, cancellationToken).ConfigureAwait(false)
            : new AssociationMeeting { Status = MeetingRules.Draft };
        MeetingRules.EnsureEditable(meeting);
        Apply(meeting, request.Fields);
        if (request.Id is null)
        {
            await meetings.AddAsync(meeting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            meetings.Update(meeting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MeetingMapping.ToDto(meeting);
    }
}
