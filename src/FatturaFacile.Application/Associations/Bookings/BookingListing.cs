// <copyright file="BookingListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Bookings;

/// <summary>The columns and projection of the bookings grid.</summary>
public static class BookingListing
{
    /// <summary>Gets the sortable and filterable columns.</summary>
    public static GridColumnMap<AssociationResourceBooking> Columns { get; } = new GridColumnMap<AssociationResourceBooking>()
        .Add("starts_at", x => x.StartsAt)
        .Add("ends_at", x => x.EndsAt)
        .Add("title", x => x.Title)
        .Add("resource_id", x => x.ResourceId)
        .Add("member_id", x => x.MemberId)
        .Add("course_id", x => x.CourseId);

    /// <summary>Builds the view of a booking.</summary>
    /// <param name="row">The booking.</param>
    /// <returns>The view.</returns>
    public static BookingDto ToDto(AssociationResourceBooking row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return new BookingDto(row.Id, row.ResourceId, row.MemberId, row.CourseId, row.Title, row.StartsAt, row.EndsAt, row.Status);
    }
}
