// <copyright file="ListDockAppointmentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;
using MediatR;

namespace FatturaFacile.Application.Wms.DockAppointments;

/// <summary>
/// Handles <see cref="ListDockAppointmentsQuery"/>.
/// </summary>
/// <param name="appointments">The dock appointments.</param>
/// <param name="reader">The appointment presenter.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListDockAppointmentsQueryHandler(IRepository<DockAppointment> appointments, DockAppointmentReader reader, IGridQuery gridQuery)
    : IRequestHandler<ListDockAppointmentsQuery, GridResult<DockAppointmentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DockAppointmentDto>> Handle(ListDockAppointmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateTime? Day(string? text) =>
        DateOnly.TryParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day)
            ? DateTime.SpecifyKind(day.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc)
            : null;

    private static IQueryable<DockAppointment> Narrow(IQueryable<DockAppointment> query, ListDockAppointmentsQuery request)
    {
        if (Guid.TryParse(request.WarehouseId, out var warehouseId))
        {
            query = query.Where(a => a.WarehouseId == warehouseId);
        }

        if (Guid.TryParse(request.DockDoorId, out var doorId))
        {
            query = query.Where(a => a.DockDoorId == doorId);
        }

        if (!string.IsNullOrEmpty(request.Direction))
        {
            var direction = request.Direction;
            query = query.Where(a => a.Direction == direction);
        }

        if (!string.IsNullOrEmpty(request.Status))
        {
            var status = request.Status;
            query = query.Where(a => a.Status == status);
        }

        if (Day(request.From) is { } from)
        {
            query = query.Where(a => a.StartsAt >= from);
        }

        if (Day(request.To) is { } to)
        {
            var end = to.AddDays(1);
            query = query.Where(a => a.StartsAt < end);
        }

        if (!string.IsNullOrEmpty(request.Search))
        {
            var term = request.Search.ToUpperInvariant();
            query = query.Where(a => a.CarrierName.ToUpperInvariant().Contains(term) || (a.Reference != null && a.Reference.ToUpperInvariant().Contains(term)));
        }

        return query;
    }

    private async Task<GridResult<DockAppointmentDto>> HandleCoreAsync(ListDockAppointmentsQuery request, CancellationToken cancellationToken)
    {
        var source = Narrow(appointments.Query(), request).OrderBy(a => a.StartsAt).ThenBy(a => a.Id);
        var result = await gridQuery.ExecuteAsync(source, DockAppointmentGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<DockAppointmentDto>(values);
        }

        var page = result.Page!;
        var items = await reader.PresentAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<DockAppointmentDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
