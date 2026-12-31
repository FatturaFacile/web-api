// <copyright file="ListFiscalDevicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="ListFiscalDevicesQuery"/>.</summary>
/// <param name="devices">The devices.</param>
/// <param name="executor">The query executor.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListFiscalDevicesQueryHandler(IRepository<FiscalPrinterDevice> devices, IQueryExecutor executor, FiscalDevicePresenter presenter) : IRequestHandler<ListFiscalDevicesQuery, GridPagedResult<FiscalDeviceDto>>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<FiscalDeviceDto>> Handle(ListFiscalDevicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Performance", "CA1862:Use the StringComparison method overloads", Justification = "Translated to SQL LOWER; StringComparison overloads cannot be translated.")]
    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "Translated to SQL LOWER.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "Translated to SQL LOWER.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "Translated to SQL LOWER.")]
    [SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "One SQL predicate over three columns.")]
    private static IQueryable<FiscalPrinterDevice> Matching(IQueryable<FiscalPrinterDevice> query, string search)
    {
        var term = search.ToLowerInvariant();
        return query.Where(d => d.Name.ToLower().Contains(term)
            || (d.MatricolaRt != null && d.MatricolaRt.ToLower().Contains(term))
            || (d.IpAddressOrSerialPort != null && d.IpAddressOrSerialPort.ToLower().Contains(term)));
    }

    private async Task<GridPagedResult<FiscalDeviceDto>> HandleCoreAsync(ListFiscalDevicesQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page ?? 1;
        var perPage = request.PerPage ?? GridRequest.DefaultPerPage;
        var query = devices.Query();
        if (request.CountryCode is { Length: > 0 } country)
        {
            query = query.Where(d => d.CountryCode == country);
        }

        if (request.Status is { Length: > 0 } status)
        {
            query = query.Where(d => d.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = Matching(query, request.Search.Trim());
        }

        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(query.OrderBy(d => d.Name).ThenBy(d => d.Id).Skip((page - 1) * perPage).Take(perPage), cancellationToken).ConfigureAwait(false);
        return new GridPagedResult<FiscalDeviceDto>([.. rows.Select(presenter.Present)], total, page, perPage);
    }
}
