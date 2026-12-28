// <copyright file="ListRetailZReportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Lists the sealed reports of the tills.</summary>
/// <param name="reports">The reports.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="tenants">The tenants.</param>
/// <param name="tenantProvider">The tenant context.</param>
public sealed class ListRetailZReportsQueryHandler(
    IRepository<PosZReport> reports,
    IGridQuery gridQuery,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider) : IRequestHandler<ListRetailZReportsQuery, GridResult<PosZReportDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PosZReportDto>> Handle(ListRetailZReportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateTime StartOf(string day, TimeZoneInfo zone, int addDays)
    {
        var local = DateOnly.ParseExact(day, "yyyy-MM-dd", CultureInfo.InvariantCulture).AddDays(addDays).ToDateTime(TimeOnly.MinValue);
        return TimeZoneInfo.ConvertTimeToUtc(local, zone);
    }

    private async Task<GridResult<PosZReportDto>> HandleCoreAsync(ListRetailZReportsQuery request, CancellationToken cancellationToken)
    {
        var zone = await CorrispettiviZone.OfAsync(tenants, tenantProvider, cancellationToken).ConfigureAwait(false);
        var source = reports.Query();
        if (request.From is { } from)
        {
            var start = StartOf(from, zone, 0);
            source = source.Where(r => r.GeneratedAt >= start);
        }

        if (request.To is { } to)
        {
            var end = StartOf(to, zone, 1);
            source = source.Where(r => r.GeneratedAt < end);
        }

        var ordered = source.OrderByDescending(r => r.GeneratedAt).ThenByDescending(r => r.Id);
        var result = await gridQuery.ExecuteAsync(ordered, RetailZReportListings.Reports, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(PosZReportRows.From);
    }
}
