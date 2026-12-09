// <copyright file="UpdateSchoolBookingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Handles <see cref="UpdateSchoolBookingCommand"/>. An invoiced booking is refused; the picnic seats of the other bookings of the
/// day are counted without this one.
/// </summary>
/// <param name="planner">Prices and places the trip.</param>
/// <param name="reader">Reads the booking.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateSchoolBookingCommandHandler(
    SchoolBookingPlanner planner,
    SchoolBookingReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateSchoolBookingCommand, SchoolBookingDto>
{
    /// <inheritdoc/>
    public Task<SchoolBookingDto> Handle(UpdateSchoolBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SchoolBookingDto> HandleCoreAsync(UpdateSchoolBookingCommand command, CancellationToken cancellationToken)
    {
        var booking = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        booking.AssertEditable();
        await planner.EnsureContactAsync(command.CustomerContactId.Value, cancellationToken).ConfigureAwait(false);
        command.ApplyTo(booking);
        var workshops = await planner.ResolveWorkshopsAsync(command.WorkshopGuids(), cancellationToken).ConfigureAwait(false);
        await planner.PriceAsync(booking, workshops, cancellationToken).ConfigureAwait(false);
        await planner.RemoveWorkshopsAsync(booking.Id, cancellationToken).ConfigureAwait(false);
        await planner.StoreWorkshopsAsync(booking, workshops, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(booking.Id, cancellationToken).ConfigureAwait(false);
    }
}
