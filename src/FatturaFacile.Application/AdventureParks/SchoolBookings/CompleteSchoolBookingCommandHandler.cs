// <copyright file="CompleteSchoolBookingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Handles <see cref="CompleteSchoolBookingCommand"/>.
/// </summary>
/// <param name="reader">Reads the booking.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CompleteSchoolBookingCommandHandler(SchoolBookingReader reader, IUnitOfWork unitOfWork)
    : IRequestHandler<CompleteSchoolBookingCommand, SchoolBookingDto>
{
    /// <inheritdoc/>
    public Task<SchoolBookingDto> Handle(CompleteSchoolBookingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SchoolBookingDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var booking = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        booking.Complete();
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(id, cancellationToken).ConfigureAwait(false);
    }
}
