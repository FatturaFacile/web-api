// <copyright file="ListSchoolBookingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Handles <see cref="ListSchoolBookingsQuery"/>.
/// </summary>
/// <param name="reader">Reads the bookings.</param>
public sealed class ListSchoolBookingsQueryHandler(SchoolBookingReader reader) : IRequestHandler<ListSchoolBookingsQuery, IReadOnlyList<SchoolBookingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<SchoolBookingDto>> Handle(ListSchoolBookingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.ListAsync(string.IsNullOrEmpty(request.Status) ? null : request.Status, cancellationToken);
    }
}
