// <copyright file="CreateSlotCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Handles <see cref="CreateSlotCommand"/>.
/// </summary>
/// <param name="slots">The slots.</param>
/// <param name="settings">The parameters of the park.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSlotCommandHandler(IRepository<SlotTemplate> slots, ParkSettingsReader settings, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateSlotCommand, SlotDto>
{
    /// <inheritdoc/>
    public Task<SlotDto> Handle(CreateSlotCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string NextColour(IReadOnlyList<string> palette, IReadOnlyList<SlotTemplate> existing)
    {
        var used = existing.Select(s => s.WristbandColor).ToHashSet(StringComparer.Ordinal);
        var free = palette.FirstOrDefault(colour => !used.Contains(colour));
        return free ?? palette[existing.Count % Math.Max(1, palette.Count)];
    }

    private async Task<SlotDto> HandleCoreAsync(CreateSlotCommand command, CancellationToken cancellationToken)
    {
        var colour = command.WristbandColor.Value;
        if (colour is null)
        {
            var park = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
            var existing = await slots.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
            colour = NextColour(park.WristbandPalette, existing);
        }

        var slot = new SlotTemplate(command.StartTime.Value!, command.EndTime.Value!, colour)
        {
            Weekdays = command.NormalizedWeekdays(),
            IsActive = command.IsActive.Value ?? true,
        };
        await slots.AddAsync(slot, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SlotDto.From(slot);
    }
}
