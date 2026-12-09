// <copyright file="UpdateSlotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Handles <see cref="UpdateSlotCommand"/>.
/// </summary>
/// <param name="lookup">Finds the slot.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSlotCommandHandler(SlotLookup lookup, IUnitOfWork unitOfWork) : IRequestHandler<UpdateSlotCommand, SlotDto>
{
    /// <inheritdoc/>
    public Task<SlotDto> Handle(UpdateSlotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SlotDto> HandleCoreAsync(UpdateSlotCommand command, CancellationToken cancellationToken)
    {
        var slot = await lookup.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var start = command.StartTime.Value ?? slot.StartTime;
        var end = command.EndTime.Value ?? slot.EndTime;
        if (SlotWindow.ToMinutes(end) <= SlotWindow.ToMinutes(start))
        {
            throw AdventureParksErrors.InvalidSlot();
        }

        slot.StartTime = start;
        slot.EndTime = end;
        slot.WristbandColor = command.WristbandColor.Value ?? slot.WristbandColor;
        slot.IsActive = command.IsActive.Value ?? slot.IsActive;
        if (command.Weekdays.HasValue)
        {
            slot.Weekdays = command.NormalizedWeekdays();
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SlotDto.From(slot);
    }
}
