// <copyright file="LegalBookBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Associations.Books;

/// <summary>Builds the books of the association from the live records; health data never appears.</summary>
/// <param name="memberships">The memberships.</param>
/// <param name="members">The members.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="years">The associative years.</param>
/// <param name="membershipTypes">The membership types.</param>
/// <param name="volunteers">The volunteers.</param>
/// <param name="reimbursements">The reimbursements.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="agendaItems">The agenda items.</param>
/// <param name="minutes">The minutes.</param>
/// <param name="protocol">The protocol register.</param>
/// <param name="protector">The field protection.</param>
/// <param name="translator">The translator.</param>
/// <param name="timeProvider">The clock.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The records the books are generated from, injected.")]
public sealed class LegalBookBuilder(
    IRepository<AssociationMembership> memberships,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IRepository<AssociationYear> years,
    IRepository<AssociationMembershipType> membershipTypes,
    IRepository<AssociationVolunteer> volunteers,
    IRepository<AssociationReimbursement> reimbursements,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingAgendaItem> agendaItems,
    IRepository<AssociationMinutes> minutes,
    IRepository<AssociationProtocolEntry> protocol,
    ISecretProtector protector,
    ITranslator translator,
    TimeProvider timeProvider)
{
    private static readonly string[] MemberColumns =
    [
        "card_number", "last_name", "first_name", "tax_code", "birth_date", "joined_on", "left_on", "year", "membership_type", "status",
        "valid_from", "valid_to", "ceased_on",
    ];

    private static readonly string[] VolunteerColumns =
    [
        "last_name", "first_name", "tax_code", "activity", "category", "started_on", "ended_on", "insurer", "insurance_policy",
        "insurance_expires_on", "reimbursed",
    ];

    private static readonly string[] MeetingColumns = ["date", "body", "title", "status", "call", "agenda", "minutes_number", "approved_on"];

    private static readonly string[] ProtocolColumns = ["number", "registered_on", "direction", "correspondent", "subject", "category", "cancelled_on"];

    /// <summary>Builds a book.</summary>
    /// <param name="book">members, volunteers, meetings or protocol.</param>
    /// <param name="year">The year; values outside 1900-2200 are ignored. Volunteers default to the current one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The book.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The book is unknown.</exception>
    public async Task<LegalBookDto> BuildAsync(string book, int? year, CancellationToken cancellationToken)
    {
        var wanted = year is >= 1900 and <= 2200 ? year : null;
        if (string.Equals(book, "volunteers", StringComparison.Ordinal))
        {
            wanted ??= timeProvider.GetUtcNow().Year;
        }

        var (columns, rows) = book switch
        {
            "members" => (MemberColumns, await MemberRowsAsync(wanted, cancellationToken).ConfigureAwait(false)),
            "volunteers" => (VolunteerColumns, await VolunteerRowsAsync(wanted!.Value, cancellationToken).ConfigureAwait(false)),
            "meetings" => (MeetingColumns, await MeetingRowsAsync(wanted, cancellationToken).ConfigureAwait(false)),
            "protocol" => (ProtocolColumns, await ProtocolRowsAsync(wanted, cancellationToken).ConfigureAwait(false)),
            _ => throw AssociationErrors.NotFound("Unknown book."),
        };

        var headers = new List<string>(columns.Length);
        foreach (var column in columns)
        {
            headers.Add(await LabelAsync("columns", column, cancellationToken).ConfigureAwait(false));
        }

        return new LegalBookDto(book, await LabelAsync("books", book, cancellationToken).ConfigureAwait(false), wanted, headers, rows);
    }

    private static string? Day(DateOnly? value) => value?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<string> LabelAsync(string group, string code, CancellationToken cancellationToken) =>
        await translator.TranslateAsync($"association_governance.{group}.{code}", cancellationToken: cancellationToken).ConfigureAwait(false) ?? code;

    private async Task<Dictionary<Guid, (AssociationMember Member, Contact? Contact)>> PeopleAsync(IEnumerable<Guid> memberIds, CancellationToken cancellationToken)
    {
        var ids = memberIds.Distinct().ToList();
        var rows = await members.ListAsync(m => ids.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var contactIds = rows.Select(m => m.ContactId).ToList();
        var people = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        return rows.ToDictionary(m => m.Id, m => (m, people.GetValueOrDefault(m.ContactId)));
    }

    private async Task<IReadOnlyList<IReadOnlyList<object?>>> MemberRowsAsync(int? year, CancellationToken cancellationToken)
    {
        var yearRows = (await years.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).ToDictionary(y => y.Id);
        var types = (await membershipTypes.ListAsync(_ => true, cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        var rows = await memberships.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        if (year is { } wanted)
        {
            var start = new DateOnly(wanted, 1, 1);
            var end = new DateOnly(wanted, 12, 31);
            rows = [.. rows.Where(r => yearRows.TryGetValue(r.YearId, out var y) && y.StartsOn <= end && y.EndsOn >= start)];
        }

        var people = await PeopleAsync(rows.Select(r => r.MemberId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .Where(r => people.ContainsKey(r.MemberId))
                .Select(r => (Row: r, Person: people[r.MemberId]))
                .OrderBy(x => x.Person.Contact?.LastName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.Person.Contact?.FirstName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(x => x.Row.ValidFrom)
                .Select(x =>
                (IReadOnlyList<object?>)[
                    x.Row.CardNumber,
                    x.Person.Contact?.LastName,
                    x.Person.Contact?.FirstName,
                    protector.Reveal(x.Person.Member.TaxCodeProtected),
                    protector.Reveal(x.Person.Member.BirthDateProtected),
                    Day(x.Person.Member.JoinedOn),
                    Day(x.Person.Member.LeftOn),
                    yearRows.GetValueOrDefault(x.Row.YearId)?.Code,
                    types.GetValueOrDefault(x.Row.MembershipTypeId)?.Name,
                    x.Row.Status,
                    Day(x.Row.ValidFrom),
                    Day(x.Row.ValidTo),
                    Day(x.Row.CeasedOn),
                ]),
        ];
    }

    private async Task<IReadOnlyList<IReadOnlyList<object?>>> VolunteerRowsAsync(int year, CancellationToken cancellationToken)
    {
        var start = new DateOnly(year, 1, 1);
        var end = new DateOnly(year, 12, 31);
        var rows = await volunteers.ListAsync(
            v => !v.IsOccasional && v.StartedOn <= end && (v.EndedOn == null || v.EndedOn >= start),
            cancellationToken).ConfigureAwait(false);
        var paid = await reimbursements.ListAsync(
            r => r.Status == "paid" && r.PaidOn >= start && r.PaidOn <= end,
            cancellationToken).ConfigureAwait(false);
        var people = await PeopleAsync(rows.Select(r => r.MemberId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.Where(r => people.ContainsKey(r.MemberId)).OrderBy(r => r.StartedOn).Select(r =>
            {
                var (member, contact) = people[r.MemberId];
                return
                (IReadOnlyList<object?>)[
                    contact?.LastName,
                    contact?.FirstName,
                    protector.Reveal(member.TaxCodeProtected),
                    r.Activity,
                    r.Category,
                    Day(r.StartedOn),
                    Day(r.EndedOn),
                    r.Insurer,
                    r.InsurancePolicy,
                    Day(r.InsuranceExpiresOn),
                    paid.Where(p => p.MemberId == r.MemberId).Sum(p => p.Amount).ToString("0.00", CultureInfo.InvariantCulture),
                ];
            }),
        ];
    }

    private async Task<IReadOnlyList<IReadOnlyList<object?>>> MeetingRowsAsync(int? year, CancellationToken cancellationToken)
    {
        var rows = await meetings.ListAsync(
            m => m.Status == "convened" || m.Status == "held" || m.Status == "closed",
            cancellationToken).ConfigureAwait(false);
        if (year is { } wanted)
        {
            rows = [.. rows.Where(m => m.ScheduledAt?.Year == wanted)];
        }

        var ids = rows.Select(m => m.Id).ToList();
        var items = await agendaItems.ListAsync(i => ids.Contains(i.MeetingId), cancellationToken).ConfigureAwait(false);
        var records = await minutes.ListAsync(r => ids.Contains(r.MeetingId), cancellationToken).ConfigureAwait(false);
        var bodies = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var body in rows.Select(m => m.Body).Distinct(StringComparer.Ordinal))
        {
            bodies[body] = await LabelAsync("body", body, cancellationToken).ConfigureAwait(false);
        }

        return
        [
            .. rows.OrderBy(m => m.ScheduledAt).Select(m =>
            {
                var record = records.FirstOrDefault(r => r.MeetingId == m.Id);
                return
                (IReadOnlyList<object?>)[
                    m.ScheduledAt?.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    string.Equals(m.Body, "other", StringComparison.Ordinal) && !string.IsNullOrWhiteSpace(m.BodyName) ? m.BodyName : bodies[m.Body],
                    m.Title,
                    m.Status,
                    m.HeldOnCall,
                    string.Join(" | ", items.Where(i => i.MeetingId == m.Id).OrderBy(i => i.Position).Select(i => string.Create(CultureInfo.InvariantCulture, $"{i.Position}. {i.Title}"))),
                    record?.Number,
                    record?.ApprovedAt?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ];
            }),
        ];
    }

    private async Task<IReadOnlyList<IReadOnlyList<object?>>> ProtocolRowsAsync(int? year, CancellationToken cancellationToken)
    {
        var rows = await protocol.ListAsync(e => year == null || e.FiscalYear == year, cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows.OrderBy(e => e.FiscalYear).ThenBy(e => e.SequentialNumber).Select(e =>
            (IReadOnlyList<object?>)[
                e.Number,
                Day(e.RegisteredOn),
                e.Direction,
                protector.Unprotect(e.CorrespondentProtected),
                e.Subject,
                e.Category,
                e.CancelledAt?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            ]),
        ];
    }
}
