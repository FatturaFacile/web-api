// <copyright file="ListBookingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Bookings;

/// <summary>Handles <see cref="ListBookingsQuery"/>.</summary>
/// <param name="bookings">The bookings.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListBookingsQueryHandler(
    IRepository<AssociationResourceBooking> bookings,
    IGridQuery gridQuery)
    : IRequestHandler<ListBookingsQuery, GridResult<BookingDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<BookingDto>> Handle(ListBookingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<GridResult<BookingDto>> HandleCoreAsync(ListBookingsQuery request, CancellationToken cancellationToken)
    {

        var source = bookings.Query().Where(b => b.Status == AssociationResourceBooking.ConfirmedStatus);
        if (request.ResourceId is { } resourceId)
        {
            source = source.Where(b => b.ResourceId == resourceId);
        }

        if (request.From is { } from)
        {
            var after = BookingClock.ToUtc(from);
            source = source.Where(b => b.EndsAt > after);
        }

        if (request.To is { } to)
        {
            var before = BookingClock.ToUtc(to);
            source = source.Where(b => b.StartsAt < before);
        }

        return gridQuery.ExecuteAsync(
            source.OrderBy(b => b.StartsAt).ThenBy(b => b.Id),
            BookingListing.Columns,
            request.Grid,
            page => page.Select(b => new BookingDto(b.Id, b.ResourceId, b.MemberId, b.CourseId, b.Title, b.StartsAt, b.EndsAt, b.Status)),
            cancellationToken);
    }
}
