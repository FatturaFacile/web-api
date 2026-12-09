// <copyright file="GetSchoolBookingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Handles <see cref="GetSchoolBookingQuery"/>.
/// </summary>
/// <param name="reader">Reads the booking.</param>
public sealed class GetSchoolBookingQueryHandler(SchoolBookingReader reader) : IRequestHandler<GetSchoolBookingQuery, SchoolBookingDto>
{
    /// <inheritdoc/>
    public Task<SchoolBookingDto> Handle(GetSchoolBookingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.FreshAsync(request.Id, cancellationToken);
    }
}
