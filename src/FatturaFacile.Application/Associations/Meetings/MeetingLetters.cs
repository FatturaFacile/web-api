// <copyright file="MeetingLetters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Writes the text of the notice of a meeting and its printable letters.</summary>
/// <param name="items">The agenda.</param>
/// <param name="texts">The localized texts.</param>
public sealed class MeetingLetters(IRepository<AssociationMeetingAgendaItem> items, MeetingTexts texts)
{
    private const int LineWidth = 90;

    /// <summary>Renders one letter per person, each starting on its own page.</summary>
    /// <param name="header">The name of the company.</param>
    /// <param name="names">The addressees.</param>
    /// <param name="body">The lines of the notice.</param>
    /// <returns>The PDF.</returns>
    public static ReadOnlyMemory<byte> Render(string header, IEnumerable<string> names, IReadOnlyList<string> body)
    {
        ArgumentNullException.ThrowIfNull(names);
        ArgumentNullException.ThrowIfNull(body);
        List<string> lines = [];
        foreach (var name in names)
        {
            while (lines.Count % SimplePdfWriter.LinesPerPage != 0)
            {
                lines.Add(string.Empty);
            }

            lines.AddRange([header, string.Empty, name, string.Empty, .. body]);
        }

        return SimplePdfWriter.Write(header, [.. lines.Skip(2)]);
    }

    /// <summary>Cuts a text into lines that fit the page.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The lines.</returns>
    public static IEnumerable<string> Wrap(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        return text.Length == 0 ? [text] : text.ReplaceLineEndings(" ").Chunk(LineWidth).Select(c => new string(c));
    }

    /// <summary>Builds the lines of the notice with its agenda.</summary>
    /// <param name="meeting">The meeting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines, wrapped.</returns>
    public Task<IReadOnlyList<string>> BodyAsync(AssociationMeeting meeting, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(meeting);
        return BodyCoreAsync(meeting, cancellationToken);
    }

    private static string When(DateTime? moment) => moment?.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture) ?? "-";

    private async Task<IReadOnlyList<string>> BodyCoreAsync(AssociationMeeting meeting, CancellationToken cancellationToken)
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
}
