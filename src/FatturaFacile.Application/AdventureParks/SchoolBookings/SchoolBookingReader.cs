// <copyright file="SchoolBookingReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Reads school bookings with their workshops.
/// </summary>
/// <param name="bookings">The bookings.</param>
/// <param name="lines">The workshops of the bookings.</param>
/// <param name="workshops">The workshops of the catalogue.</param>
public sealed class SchoolBookingReader(
    IRepository<SchoolBooking> bookings,
    IRepository<SchoolBookingWorkshop> lines,
    IRepository<EducationalWorkshop> workshops)
{
    /// <summary>Gets a booking of the active tenant.</summary>
    /// <param name="id">The booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked booking.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such booking.</exception>
    public async Task<SchoolBooking> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await bookings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AdventureParksErrors.SchoolBooking();

    /// <summary>Gets a booking as returned to the client.</summary>
    /// <param name="id">The identifier of the booking.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The booking.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">There is no such booking.</exception>
    public async Task<SchoolBookingDto> FreshAsync(Guid id, CancellationToken cancellationToken)
    {
        var booking = await RequireAsync(id, cancellationToken).ConfigureAwait(false);
        return (await AssembleAsync([booking], cancellationToken).ConfigureAwait(false)).Single();
    }

    /// <summary>Lists the bookings, the latest visit first.</summary>
    /// <param name="status">Only this state.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bookings by visit date (descending) and institute.</returns>
    public async Task<IReadOnlyList<SchoolBookingDto>> ListAsync(string? status, CancellationToken cancellationToken)
    {
        var rows = await bookings.ListAsync(b => status == null || b.Status == status, cancellationToken).ConfigureAwait(false);
        var ordered = rows
            .OrderByDescending(b => b.VisitDate)
            .ThenBy(b => b.InstituteName, StringComparer.Ordinal)
            .ThenBy(b => b.Id)
            .ToList();
        return await AssembleAsync(ordered, cancellationToken).ConfigureAwait(false);
    }

    private async Task<List<SchoolBookingDto>> AssembleAsync(IReadOnlyList<SchoolBooking> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(b => b.Id).ToList();
        var lineRows = await lines.ListAsync(l => ids.Contains(l.SchoolBookingId), cancellationToken).ConfigureAwait(false);
        var workshopIds = lineRows.Select(l => l.WorkshopId).Distinct().ToList();
        var codes = (await workshops.ListAsync(w => workshopIds.Contains(w.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(w => w.Id, w => w.Code);
        var byBooking = lineRows.ToLookup(l => l.SchoolBookingId);
        return
        [
            .. rows.Select(booking => SchoolBookingDto.From(
                booking,
                [
                    .. byBooking[booking.Id]
                        .Select(l => new SchoolBookingWorkshopDto(l.WorkshopId, codes.GetValueOrDefault(l.WorkshopId), l.QuantityStudents))
                        .OrderBy(l => l.Code, StringComparer.Ordinal)
                        .ThenBy(l => l.WorkshopId),
                ])),
        ];
    }
}
