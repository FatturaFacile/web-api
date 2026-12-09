// <copyright file="DeleteSlotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Handles <see cref="DeleteSlotCommand"/>.
/// </summary>
/// <param name="lookup">Finds the slot.</param>
/// <param name="slots">The slots.</param>
/// <param name="tickets">The tickets.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSlotCommandHandler(SlotLookup lookup, IRepository<SlotTemplate> slots, IRepository<Ticket> tickets, IDateTimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteSlotCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteSlotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var slot = await lookup.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        var today = DateOnly.FromDateTime(clock.UtcNow);
        var open = await tickets
            .AnyAsync(
                t => t.SlotTemplateId == slot.Id && t.Status != TicketStatuses.Returned && t.Status != TicketStatuses.NoShow && t.SlotDate >= today,
                cancellationToken)
            .ConfigureAwait(false);
        if (open)
        {
            throw AdventureParksErrors.SlotBooked(slot.Id);
        }

        slots.Remove(slot);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
