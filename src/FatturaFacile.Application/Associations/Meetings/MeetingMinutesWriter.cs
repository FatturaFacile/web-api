// <copyright file="MeetingMinutesWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Associations.Ballots;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Writes the draft of the minutes: attendance, proxies, quorum, agenda, decisions and ballot results.</summary>
/// <param name="participants">The participants.</param>
/// <param name="items">The agenda.</param>
/// <param name="ballots">The ballots.</param>
/// <param name="roster">The names.</param>
/// <param name="texts">The translations.</param>
public sealed class MeetingMinutesWriter(
    IRepository<AssociationMeetingParticipant> participants,
    IRepository<AssociationMeetingAgendaItem> items,
    IRepository<AssociationBallot> ballots,
    MeetingRoster roster,
    MeetingTexts texts)
{
    /// <summary>Writes the title and the text.</summary>
    /// <param name="meeting">The meeting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The title and the text.</returns>
    public Task<(string Title, string Body)> WriteAsync(AssociationMeeting meeting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(meeting);
        return WriteCoreAsync(meeting, cancellationToken);
    }

    private async Task<(string Title, string Body)> WriteCoreAsync(AssociationMeeting meeting, CancellationToken cancellationToken)
    {
        var bodyName = await texts.BodyAsync(meeting, cancellationToken).ConfigureAwait(false);
        var date = meeting.HeldAt?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? string.Empty;
        var title = await texts.TextAsync("minutes_title", $"Minutes of the {bodyName} of {date}", cancellationToken, ("body", bodyName), ("date", date)).ConfigureAwait(false);
        List<string> lines = [await OpeningAsync(meeting, bodyName, cancellationToken).ConfigureAwait(false), string.Empty];
        await AttendanceAsync(meeting, lines, cancellationToken).ConfigureAwait(false);
        await AgendaAsync(meeting, lines, cancellationToken).ConfigureAwait(false);
        return (title, string.Join('\n', lines));
    }

    private async Task<string> OpeningAsync(AssociationMeeting meeting, string bodyName, CancellationToken cancellationToken)
    {
        var held = meeting.HeldAt?.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) ?? string.Empty;
        var place = meeting.Location ?? meeting.OnlineUrl ?? "-";
        var key = meeting.HeldOnCall ?? "first";
        var call = await texts.TextAsync("call." + key, key, cancellationToken).ConfigureAwait(false);
        return await texts.TextAsync(
            "minutes_opening",
            $"On {held} the {bodyName} met at {place}, on {call}.",
            cancellationToken,
            ("date", held),
            ("body", bodyName),
            ("location", place),
            ("call", call)).ConfigureAwait(false);
    }

    private async Task AttendanceAsync(AssociationMeeting meeting, List<string> lines, CancellationToken cancellationToken)
    {
        var people = await roster.ReadAsync(meeting.Id, cancellationToken).ConfigureAwait(false);
        var names = people.ToDictionary(p => p.Id, p => p.Name);
        lines.Add(await texts.TextAsync("present", "Present:", cancellationToken).ConfigureAwait(false));
        foreach (var person in people.Where(p => MeetingQuorum.IsAttending(p.Attendance)))
        {
            var mode = await texts.TextAsync("attendance." + person.Attendance, person.Attendance, cancellationToken).ConfigureAwait(false);
            lines.Add($"- {person.Name} ({mode})");
        }

        foreach (var person in people.Where(p => p.ProxyHolderId is not null))
        {
            var holder = names.GetValueOrDefault(person.ProxyHolderId!.Value, string.Empty);
            lines.Add("- " + await texts.TextAsync("represented_by", $"{person.Name}, represented by {holder}", cancellationToken, ("name", person.Name), ("holder", holder)).ConfigureAwait(false));
        }

        var rows = await participants.ListAsync(p => p.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
        var quorum = MeetingQuorum.Compute(meeting, rows);
        lines.Add(string.Empty);
        lines.Add(await texts.TextAsync("quorum_line", string.Create(CultureInfo.InvariantCulture, $"{quorum.Counted} of {quorum.Eligible} voters present or represented."), cancellationToken, ("counted", quorum.Counted), ("eligible", quorum.Eligible)).ConfigureAwait(false));
        lines.Add(string.Empty);
    }

    private async Task AgendaAsync(AssociationMeeting meeting, List<string> lines, CancellationToken cancellationToken)
    {
        lines.Add(await texts.TextAsync("agenda", "Agenda", cancellationToken).ConfigureAwait(false));
        var closed = await ballots.ListAsync(b => b.MeetingId == meeting.Id && b.Status == AssociationBallot.ClosedStatus, cancellationToken).ConfigureAwait(false);
        var agenda = await items.ListAsync(i => i.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
        foreach (var item in agenda.OrderBy(i => i.Position))
        {
            lines.Add(string.Empty);
            lines.Add(string.Create(CultureInfo.InvariantCulture, $"{item.Position}. {item.Title}"));
            if (!string.IsNullOrWhiteSpace(item.Description))
            {
                lines.Add(item.Description);
            }

            if (item.Decision is not null)
            {
                var decision = await texts.TextAsync("decision." + item.Decision, item.Decision, cancellationToken).ConfigureAwait(false);
                lines.Add(await texts.TextAsync("decision_line", $"Decision: {decision}.", cancellationToken, ("decision", decision)).ConfigureAwait(false));
            }

            foreach (var ballot in closed.Where(b => b.AgendaItemId == item.Id))
            {
                lines.Add(await BallotAsync(ballot, cancellationToken).ConfigureAwait(false));
            }
        }

        foreach (var ballot in closed.Where(b => b.AgendaItemId is null))
        {
            lines.Add(string.Empty);
            lines.Add(await BallotAsync(ballot, cancellationToken).ConfigureAwait(false));
        }
    }

    private Task<string> BallotAsync(AssociationBallot ballot, CancellationToken cancellationToken)
    {
        var tally = ballot.ResultsJson is null ? null : JsonSerializer.Deserialize<BallotTallyDto>(ballot.ResultsJson);
        var counts = tally is null ? string.Empty : string.Join(", ", tally.Counts.Select(c => string.Create(CultureInfo.InvariantCulture, $"{c.Key}: {c.Value}")));
        var outcome = tally?.Outcome ?? string.Empty;
        return texts.TextAsync(
            "ballot_line",
            $"Ballot \"{ballot.Question}\": {counts}. Outcome: {outcome}.",
            cancellationToken,
            ("question", ballot.Question),
            ("counts", counts),
            ("outcome", outcome));
    }
}
