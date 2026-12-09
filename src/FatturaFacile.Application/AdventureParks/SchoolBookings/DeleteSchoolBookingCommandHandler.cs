// <copyright file="DeleteSchoolBookingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Handles <see cref="DeleteSchoolBookingCommand"/>: only a draft can be deleted.
/// </summary>
/// <param name="reader">Reads the booking.</param>
/// <param name="planner">Removes the workshops of the booking.</param>
/// <param name="bookings">The bookings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteSchoolBookingCommandHandler(
    SchoolBookingReader reader,
    SchoolBookingPlanner planner,
    IRepository<SchoolBooking> bookings,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteSchoolBookingCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteSchoolBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var booking = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        booking.AssertDeletable();
        await planner.RemoveWorkshopsAsync(id, cancellationToken).ConfigureAwait(false);
        bookings.Remove(booking);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
