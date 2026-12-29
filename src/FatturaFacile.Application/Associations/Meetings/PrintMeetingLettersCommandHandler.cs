// <copyright file="PrintMeetingLettersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="PrintMeetingLettersCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="roster">The participants.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="letters">The notice text and letters.</param>
/// <param name="currentUser">The acting user.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class PrintMeetingLettersCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    MeetingRoster roster,
    IRepository<AssociationDelivery> deliveries,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    MeetingLetters letters,
    ICurrentUserService currentUser,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PrintMeetingLettersCommand, AssociationFileDto>
{
    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(PrintMeetingLettersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationFileDto> HandleCoreAsync(PrintMeetingLettersCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        var people = await roster.ReadAsync(meeting.Id, cancellationToken).ConfigureAwait(false);
        if (request.ParticipantIds.Count > 0)
        {
            people = [.. people.Where(p => request.ParticipantIds.Contains(p.Id))];
        }

        if (people.Count == 0)
        {
            throw AssociationErrors.RuleViolation("association_governance.no_participants", "The meeting has no participants.");
        }

        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var header = tenant?.Name ?? string.Empty;
        var body = await letters.BodyAsync(meeting, cancellationToken).ConfigureAwait(false);
        await RecordAsync(meeting, people, cancellationToken).ConfigureAwait(false);
        var content = MeetingLetters.Render(header, people.Select(p => p.Name), body);
        return new AssociationFileDto(content, "application/pdf", $"notice-{meeting.Id}.pdf");
    }

    private async Task RecordAsync(AssociationMeeting meeting, IReadOnlyList<MeetingRosterEntryDto> people, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        foreach (var person in people)
        {
            await deliveries.AddAsync(
                new AssociationDelivery
                {
                    SubjectType = AssociationDelivery.MeetingNoticeSubject,
                    SubjectId = meeting.Id,
                    MemberId = person.MemberId,
                    Channel = AssociationDelivery.LetterChannel,
                    Status = AssociationDelivery.PrintedStatus,
                    SentBy = currentUser.UserId,
                    AttemptedAt = now,
                },
                cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(meeting.Status, MeetingRules.Draft, StringComparison.Ordinal))
        {
            meeting.Status = MeetingRules.Convened;
            meeting.ConvenedAt = now;
            meetings.Update(meeting);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
