// <copyright file="CancelBookingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Bookings;

/// <summary>Handles <see cref="CancelBookingCommand"/>.</summary>
/// <param name="bookings">The bookings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CancelBookingCommandHandler(
    IRepository<AssociationResourceBooking> bookings,
    IUnitOfWork unitOfWork)
    : IRequestHandler<CancelBookingCommand, BookingDto>
{
    /// <inheritdoc/>
    public Task<BookingDto> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BookingDto> HandleCoreAsync(CancelBookingCommand request, CancellationToken cancellationToken)
    {

        var booking = await bookings.GetByIdAsync(request.BookingId, cancellationToken).ConfigureAwait(false)
            ?? throw AssociationErrors.NotFound("Booking not found.");
        booking.Status = AssociationResourceBooking.CancelledStatus;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return BookingListing.ToDto(booking);
    }
}
