// <copyright file="PrintMeetingLettersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="PrintMeetingLettersCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="items">The agenda.</param>
/// <param name="roster">The participants.</param>
/// <param name="deliveries">The deliveries.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="texts">The translations.</param>
/// <param name="currentUser">The acting user.</param>
/// <param name="timeProvider">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class PrintMeetingLettersCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingAgendaItem> items,
    MeetingRoster roster,
    IRepository<AssociationDelivery> deliveries,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider,
    MeetingTexts texts,
    ICurrentUserService currentUser,
    TimeProvider timeProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<PrintMeetingLettersCommand, AssociationFileDto>
{
    private const int LineWidth = 90;

    /// <inheritdoc/>
    public Task<AssociationFileDto> Handle(PrintMeetingLettersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IEnumerable<string> Wrap(string text) =>
        text.Length == 0 ? [text] : text.ReplaceLineEndings(" ").Chunk(LineWidth).Select(c => new string(c));

    private static string When(DateTime? moment) => moment?.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) ?? "-";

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
        var body = await LetterBodyAsync(meeting, cancellationToken).ConfigureAwait(false);
        List<string> lines = [];
        foreach (var person in people)
        {
            // Every letter starts on its own page.
            while (lines.Count % SimplePdfWriter.LinesPerPage != 0)
            {
                lines.Add(string.Empty);
            }

            lines.AddRange([header, string.Empty, person.Name, string.Empty, .. body]);
        }

        await RecordAsync(meeting, people, cancellationToken).ConfigureAwait(false);
        var content = SimplePdfWriter.Write(header, [.. lines.Skip(2)]);
        return new AssociationFileDto(content, "application/pdf", $"notice-{meeting.Id}.pdf");
    }

    private async Task<List<string>> LetterBodyAsync(AssociationMeeting meeting, CancellationToken cancellationToken)
    {
        var bodyName = await texts.BodyAsync(meeting, cancellationToken).ConfigureAwait(false);
        List<string> text =
        [
            await texts.TextAsync("notice_intro", $"Notice of meeting: {bodyName}", cancellationToken, ("body", bodyName)).ConfigureAwait(false),
            meeting.Title,
            await texts.TextAsync("notice_when", $"Date and time: {When(meeting.ScheduledAt)}", cancellationToken, ("date", When(meeting.ScheduledAt))).ConfigureAwait(false),
        ];
        if (meeting.SecondCallAt is not null)
        {
            text.Add(await texts.TextAsync("notice_second_call", $"Second call: {When(meeting.SecondCallAt)}", cancellationToken, ("date", When(meeting.SecondCallAt))).ConfigureAwait(false));
        }

        if (!string.IsNullOrWhiteSpace(meeting.Location))
        {
            text.Add(await texts.TextAsync("notice_where", $"Place: {meeting.Location}", cancellationToken, ("location", meeting.Location)).ConfigureAwait(false));
        }

        if (!string.IsNullOrWhiteSpace(meeting.OnlineUrl))
        {
            text.Add(await texts.TextAsync("notice_online", $"Link: {meeting.OnlineUrl}", cancellationToken, ("url", meeting.OnlineUrl)).ConfigureAwait(false));
        }

        if (!string.IsNullOrWhiteSpace(meeting.Subject))
        {
            text.Add(meeting.Subject);
        }

        text.Add(string.Empty);
        text.Add(await texts.TextAsync("agenda", "Agenda", cancellationToken).ConfigureAwait(false));
        var agenda = await items.ListAsync(i => i.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
        text.AddRange(agenda.OrderBy(i => i.Position).Select(i => string.Create(CultureInfo.InvariantCulture, $"{i.Position}. {i.Title}")));
        return [.. text.SelectMany(Wrap)];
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
