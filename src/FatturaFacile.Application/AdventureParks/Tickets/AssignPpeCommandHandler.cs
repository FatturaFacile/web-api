// <copyright file="AssignPpeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Handles <see cref="AssignPpeCommand"/>: the dressing desk hands out equipment only after the waiver, never when the item is
/// blocked (status, end of life, overdue EN 365 inspection).
/// </summary>
/// <param name="reader">Reads the tickets.</param>
/// <param name="participants">The participants.</param>
/// <param name="assets">The equipment.</param>
/// <param name="assignments">The equipment handed out.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignPpeCommandHandler(
    TicketReader reader,
    IRepository<TicketParticipant> participants,
    IRepository<PpeAsset> assets,
    IRepository<TicketPpeAssignment> assignments,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<AssignPpeCommand, TicketDto>
{
    /// <inheritdoc/>
    public Task<TicketDto> Handle(AssignPpeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool EveryoneHasHarness(
        IReadOnlyList<TicketParticipant> people,
        IReadOnlyList<TicketPpeAssignment> open,
        IReadOnlyDictionary<Guid, PpeAsset> heldAssets,
        TicketParticipant receiver,
        PpeAsset received)
    {
        var equipped = open
            .Where(a => string.Equals(heldAssets[a.PpeAssetId].Category, PpeCategories.Harness, StringComparison.Ordinal))
            .Select(a => a.ParticipantId)
            .ToHashSet();
        if (string.Equals(received.Category, PpeCategories.Harness, StringComparison.Ordinal))
        {
            _ = equipped.Add(receiver.Id);
        }

        return people.All(p => equipped.Contains(p.Id));
    }

    private async Task<TicketDto> HandleCoreAsync(AssignPpeCommand command, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var ticket = await reader.RequireAsync(command.TicketId, cancellationToken).ConfigureAwait(false);
        var people = await participants.ListAsync(p => p.TicketId == ticket.Id, cancellationToken).ConfigureAwait(false);
        ticket.AssertWaiverCovers(people.Count);
        var participant = people.FirstOrDefault(p => p.Id == command.ParticipantId) ?? throw AdventureParksErrors.Participant(command.ParticipantId!.Value);

        var barcode = command.Barcode!;
        var asset = (await assets.ListAsync(a => a.SerialCode == barcode, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw AdventureParksErrors.Barcode(barcode);
        if (asset.BlockedReason(today) is { } reason)
        {
            // An item that ran out of life or inspection is blocked for good: the status change must survive the refusal.
            _ = asset.SyncStatus(today);
            assets.Update(asset);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            throw asset.BlockedException(reason);
        }

        if (!string.Equals(asset.Size, PpeSizes.Universal, StringComparison.Ordinal) && !string.Equals(asset.Size, participant.Size, StringComparison.Ordinal))
        {
            throw AdventureParksErrors.SizeMismatch(asset.SerialCode, asset.Size, participant.Size);
        }

        var open = await assignments.ListAsync(a => a.TicketId == ticket.Id && a.ReturnedAt == null, cancellationToken).ConfigureAwait(false);
        var heldAssets = await HeldAsync(open, cancellationToken).ConfigureAwait(false);
        if (open.Any(a => a.ParticipantId == participant.Id && string.Equals(heldAssets[a.PpeAssetId].Category, asset.Category, StringComparison.Ordinal)))
        {
            throw AdventureParksErrors.AlreadyAssigned(asset.Category);
        }

        asset.Assign(today);
        assets.Update(asset);
        await assignments.AddAsync(new TicketPpeAssignment(ticket.Id, participant.Id, asset.Id, now), cancellationToken).ConfigureAwait(false);
        if (string.Equals(ticket.Status, TicketStatuses.WaiverSigned, StringComparison.Ordinal) && EveryoneHasHarness(people, open, heldAssets, participant, asset))
        {
            ticket.Equip();
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(ticket.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyDictionary<Guid, PpeAsset>> HeldAsync(IReadOnlyList<TicketPpeAssignment> open, CancellationToken cancellationToken)
    {
        var ids = open.Select(a => a.PpeAssetId).Distinct().ToList();
        var rows = await assets.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(a => a.Id);
    }
}
