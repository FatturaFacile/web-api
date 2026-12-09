// <copyright file="CreateSchoolBookingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Handles <see cref="CreateSchoolBookingCommand"/>.
/// </summary>
/// <param name="planner">Prices and places the trip.</param>
/// <param name="bookings">The bookings.</param>
/// <param name="reader">Reads the booking back.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateSchoolBookingCommandHandler(
    SchoolBookingPlanner planner,
    IRepository<SchoolBooking> bookings,
    SchoolBookingReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateSchoolBookingCommand, SchoolBookingDto>
{
    /// <inheritdoc/>
    public Task<SchoolBookingDto> Handle(CreateSchoolBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SchoolBookingDto> HandleCoreAsync(CreateSchoolBookingCommand command, CancellationToken cancellationToken)
    {
        await planner.EnsureContactAsync(command.CustomerContactId.Value, cancellationToken).ConfigureAwait(false);
        var workshops = await planner.ResolveWorkshopsAsync(command.WorkshopGuids(), cancellationToken).ConfigureAwait(false);
        var booking = new SchoolBooking(
            command.InstituteName.Value!,
            command.IpaOfficeCode.Value!,
            command.VisitDate.Value!.Value,
            command.StartTime.Value!,
            command.EndTime.Value!,
            command.PayingStudents.Value!.Value);
        command.ApplyTo(booking);
        await planner.PriceAsync(booking, workshops, cancellationToken).ConfigureAwait(false);
        await bookings.AddAsync(booking, cancellationToken).ConfigureAwait(false);
        await planner.StoreWorkshopsAsync(booking, workshops, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(booking.Id, cancellationToken).ConfigureAwait(false);
    }
}
