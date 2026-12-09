// <copyright file="TicketReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Reads tickets with their lines, participants, equipment and waiver.
/// </summary>
/// <param name="tickets">The tickets.</param>
/// <param name="lines">The lines.</param>
/// <param name="participants">The participants.</param>
/// <param name="assignments">The equipment handed out.</param>
/// <param name="assets">The equipment.</param>
/// <param name="waivers">The waivers.</param>
public sealed class TicketReader(
    IRepository<Ticket> tickets,
    IRepository<TicketLine> lines,
    IRepository<TicketParticipant> participants,
    IRepository<TicketPpeAssignment> assignments,
    IRepository<PpeAsset> assets,
    IRepository<SafetyWaiver> waivers)
{
    /// <summary>Gets a ticket of the active tenant.</summary>
    /// <param name="id">The ticket.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked ticket.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such ticket.</exception>
    public async Task<Ticket> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await tickets.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AdventureParksErrors.Ticket();

    /// <summary>Gets a ticket as returned to the client.</summary>
    /// <param name="id">The identifier of the ticket.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such ticket.</exception>
    public async Task<TicketDto> FreshAsync(Guid id, CancellationToken cancellationToken)
    {
        var ticket = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return Assemble(await LoadAsync([ticket], cancellationToken).ConfigureAwait(false)).Single();
    }

    /// <summary>Lists the tickets of a day and a state by slot time.</summary>
    /// <param name="date">Only this day.</param>
    /// <param name="status">Only this state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tickets.</returns>
    public async Task<IReadOnlyList<TicketDto>> ListAsync(DateOnly? date, string? status, CancellationToken cancellationToken)
    {
        var rows = await tickets
            .ListAsync(t => (date == null || t.SlotDate == date) && (status == null || t.Status == status), cancellationToken)
            .ConfigureAwait(false);
        var ordered = rows
            .OrderBy(t => t.SlotDate)
            .ThenBy(t => t.StartTime, StringComparer.Ordinal)
            .ThenBy(t => t.BookingCode, StringComparer.Ordinal)
            .ToList();
        return Assemble(await LoadAsync(ordered, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Scanner lookup: finds a ticket by its booking code or by its public token (also as read from the QR code of the waiver).</summary>
    /// <param name="value">The code or the token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">No ticket matches.</exception>
    public Task<TicketDto> ByCodeOrTokenAsync(string value, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(value);
        return FindByCodeOrTokenAsync(value.Trim(), cancellationToken);
    }

    private static List<TicketDto> Assemble(TicketGraph graph) =>
        [.. graph.Tickets.Select(ticket => ToDto(ticket, graph))];

    private static TicketDto ToDto(Ticket ticket, TicketGraph graph)
    {
        var waiver = graph.Waivers.GetValueOrDefault(ticket.Id);
        var sizeOrder = AdventureParksDefaults.BookableSizes.ToList();
        return new TicketDto(
            ticket.Id,
            ticket.BookingCode,
            ticket.PublicToken,
            ticket.SlotDate,
            new TicketSlotDto(ticket.SlotTemplateId, ticket.StartTime, ticket.EndTime, ticket.WristbandColor),
            ticket.ContactName,
            ticket.ContactEmail,
            ticket.ContactPhone,
            ticket.Headcount,
            [
                .. graph.Lines[ticket.Id]
                    .OrderBy(l => sizeOrder.IndexOf(l.Size))
                    .Select(l => new TicketLineDto(l.Size, l.Quantity)),
            ],
            [
                .. graph.Participants[ticket.Id]
                    .OrderByDescending(p => p.IsSigner)
                    .ThenBy(p => p.FullName, StringComparer.Ordinal)
                    .ThenBy(p => p.Id)
                    .Select(p => ToDto(p, graph)),
            ],
            ticket.WristbandColor,
            ticket.PaymentStatus,
            ticket.Status,
            waiver is not null,
            "/waiver/" + ticket.PublicToken,
            waiver?.BriefingCompletedAt is not null,
            ticket.CreatedAt);
    }

    private static TicketParticipantDto ToDto(TicketParticipant participant, TicketGraph graph) =>
        new(
            participant.Id,
            participant.FullName,
            participant.IsMinor,
            participant.BirthDate,
            participant.HeightCm,
            participant.WeightKg,
            participant.Size,
            [
                .. graph.Assignments[participant.Id]
                    .OrderBy(a => a.AssignedAt)
                    .ThenBy(a => a.Id)
                    .Select(a =>
                    {
                        var asset = graph.Assets.GetValueOrDefault(a.PpeAssetId);
                        return new TicketAssignmentDto(a.Id, a.PpeAssetId, asset?.SerialCode, asset?.Category, a.AssignedAt, a.ReturnedAt);
                    }),
            ]);

    private async Task<TicketDto> FindByCodeOrTokenAsync(string term, CancellationToken cancellationToken)
    {
        var code = term.ToUpperInvariant();
        var rows = await tickets.ListAsync(t => t.BookingCode == code || t.PublicToken == term, cancellationToken).ConfigureAwait(false);
        var ticket = rows.OrderBy(t => t.SlotDate).ThenBy(t => t.BookingCode, StringComparer.Ordinal).FirstOrDefault()
            ?? throw AdventureParksErrors.Ticket(term);
        return Assemble(await LoadAsync([ticket], cancellationToken).ConfigureAwait(false)).Single();
    }

    private async Task<TicketGraph> LoadAsync(IReadOnlyList<Ticket> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(t => t.Id).ToList();
        var lineRows = await lines.ListAsync(l => ids.Contains(l.TicketId), cancellationToken).ConfigureAwait(false);
        var participantRows = await participants.ListAsync(p => ids.Contains(p.TicketId), cancellationToken).ConfigureAwait(false);
        var assignmentRows = await assignments.ListAsync(a => ids.Contains(a.TicketId), cancellationToken).ConfigureAwait(false);
        var waiverRows = await waivers.ListAsync(w => ids.Contains(w.TicketId), cancellationToken).ConfigureAwait(false);
        var assetIds = assignmentRows.Select(a => a.PpeAssetId).Distinct().ToList();
        var assetRows = await assets.ListAsync(a => assetIds.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        return new TicketGraph(
            rows,
            lineRows.ToLookup(l => l.TicketId),
            participantRows.ToLookup(p => p.TicketId),
            assignmentRows.ToLookup(a => a.ParticipantId),
            assetRows.ToDictionary(a => a.Id),
            waiverRows.GroupBy(w => w.TicketId).ToDictionary(g => g.Key, g => g.OrderBy(w => w.SignedAt).First()));
    }

    private sealed record TicketGraph(
        IReadOnlyList<Ticket> Tickets,
        ILookup<Guid, TicketLine> Lines,
        ILookup<Guid, TicketParticipant> Participants,
        ILookup<Guid, TicketPpeAssignment> Assignments,
        IReadOnlyDictionary<Guid, PpeAsset> Assets,
        IReadOnlyDictionary<Guid, SafetyWaiver> Waivers);
}
