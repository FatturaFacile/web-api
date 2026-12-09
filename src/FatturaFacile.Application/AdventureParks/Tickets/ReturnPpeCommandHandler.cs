// <copyright file="ReturnPpeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Tickets;

/// <summary>
/// Handles <see cref="ReturnPpeCommand"/>.
/// </summary>
/// <param name="reader">Reads the tickets.</param>
/// <param name="assets">The equipment.</param>
/// <param name="assignments">The equipment handed out.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReturnPpeCommandHandler(
    TicketReader reader,
    IRepository<PpeAsset> assets,
    IRepository<TicketPpeAssignment> assignments,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ReturnPpeCommand, TicketDto>
{
    private const decimal MinutesPerHour = 60m;

    /// <inheritdoc/>
    public Task<TicketDto> Handle(ReturnPpeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TicketDto> HandleCoreAsync(ReturnPpeCommand command, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var ticket = await reader.RequireAsync(command.TicketId, cancellationToken).ConfigureAwait(false);
        var hours = command.UsageHours ?? (ticket.Window().DurationMinutes / MinutesPerHour);

        var all = await assignments.ListAsync(a => a.TicketId == ticket.Id, cancellationToken).ConfigureAwait(false);
        var open = all.Where(a => a.IsOpen).ToList();
        var ids = open.Select(a => a.PpeAssetId).Distinct().ToList();
        var held = (await assets.ListAsync(a => ids.Contains(a.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id);

        if (command.Barcodes is { Count: > 0 } barcodes)
        {
            var serials = open.Select(a => held[a.PpeAssetId].SerialCode).ToHashSet(StringComparer.Ordinal);
            if (barcodes.FirstOrDefault(b => !serials.Contains(b)) is { } missing)
            {
                throw AdventureParksErrors.NotOutOnTicket(missing);
            }

            open = [.. open.Where(a => barcodes.Contains(held[a.PpeAssetId].SerialCode, StringComparer.Ordinal))];
        }

        foreach (var assignment in open)
        {
            var asset = held[assignment.PpeAssetId];
            asset.Release(hours, today);
            assets.Update(asset);
            assignment.Close(now, hours);
            assignments.Update(assignment);
        }

        if (all.Count > 0 && all.All(a => !a.IsOpen) && ticket.CanTransitionTo(TicketStatuses.Returned))
        {
            ticket.MarkReturned();
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(ticket.Id, cancellationToken).ConfigureAwait(false);
    }
}
