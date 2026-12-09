// <copyright file="GetSlotAvailabilityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AdventureParks.Common;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Slots;

/// <summary>
/// Handles <see cref="GetSlotAvailabilityQuery"/>.
/// </summary>
/// <param name="availability">The availability engine.</param>
/// <param name="clock">The clock.</param>
public sealed class GetSlotAvailabilityQueryHandler(SlotAvailability availability, IDateTimeProvider clock) : IRequestHandler<GetSlotAvailabilityQuery, AvailabilityDto>
{
    /// <inheritdoc/>
    public Task<AvailabilityDto> Handle(GetSlotAvailabilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Date, cancellationToken);
    }

    private async Task<AvailabilityDto> HandleCoreAsync(string? date, CancellationToken cancellationToken)
    {
        var day = ParkDay.Resolve(date, clock);
        return new AvailabilityDto(day, await availability.SlotsForAsync(day, cancellationToken).ConfigureAwait(false));
    }
}
