// <copyright file="AssociationBoardAgenda.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>Puts enrolment applications that need the board on the agenda of its next meeting. The caller saves.</summary>
/// <param name="meetings">The meetings.</param>
/// <param name="items">The agenda items.</param>
/// <param name="translator">The translator.</param>
/// <param name="timeProvider">The clock.</param>
public sealed class AssociationBoardAgenda(
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingAgendaItem> items,
    ITranslator translator,
    TimeProvider timeProvider)
{
    /// <summary>Adds the point of an application, preparing a draft board meeting when none is coming.</summary>
    /// <param name="applicationId">The application.</param>
    /// <param name="applicantName">The name of the applicant.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reference of the decision to come.</returns>
    public async Task<string> AddApplicationAsync(Guid applicationId, string applicantName, CancellationToken cancellationToken)
    {
        var now = timeProvider.GetUtcNow().UtcDateTime;
        var coming = await meetings.ListAsync(
            m => m.Body == "board" && (m.ScheduledAt == null || m.ScheduledAt >= now),
            cancellationToken).ConfigureAwait(false);
        var meeting = coming.Where(m => string.Equals(m.Status, "draft", StringComparison.Ordinal) || string.Equals(m.Status, "convened", StringComparison.Ordinal)).OrderBy(m => m.ScheduledAt is null).ThenBy(m => m.ScheduledAt).FirstOrDefault();
        var position = 1;
        if (meeting is null)
        {
            meeting = new AssociationMeeting
            {
                Body = "board",
                Title = await translator.TranslateAsync("association_governance.board_queue_title", cancellationToken: cancellationToken).ConfigureAwait(false)
                    ?? "Board: enrolment applications",
            };
            await meetings.AddAsync(meeting, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var existing = await items.ListAsync(i => i.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
            position = existing.Count == 0 ? 1 : existing.Max(i => i.Position) + 1;
        }

        var parameters = new Dictionary<string, object?>(StringComparer.Ordinal) { ["name"] = applicantName };
        var title = await translator.TranslateAsync("association_governance.application_item", parameters: parameters, cancellationToken: cancellationToken).ConfigureAwait(false)
            ?? $"Enrolment application of {applicantName}";
        await items.AddAsync(
            new AssociationMeetingAgendaItem { MeetingId = meeting.Id, ApplicationId = applicationId, Position = position, Title = title },
            cancellationToken).ConfigureAwait(false);
        return $"meeting:{meeting.Id}";
    }
}
