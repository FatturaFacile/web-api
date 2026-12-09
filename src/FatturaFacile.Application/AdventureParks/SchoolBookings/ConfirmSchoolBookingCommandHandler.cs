// <copyright file="ConfirmSchoolBookingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Handles <see cref="ConfirmSchoolBookingCommand"/>.
/// </summary>
/// <param name="reader">Reads the booking.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfirmSchoolBookingCommandHandler(SchoolBookingReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<ConfirmSchoolBookingCommand, SchoolBookingDto>
{
    /// <inheritdoc/>
    public Task<SchoolBookingDto> Handle(ConfirmSchoolBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SchoolBookingDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var booking = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        booking.Confirm();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(id, cancellationToken).ConfigureAwait(false);
    }
}
