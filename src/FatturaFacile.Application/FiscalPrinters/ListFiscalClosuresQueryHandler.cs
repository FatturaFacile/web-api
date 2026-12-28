// <copyright file="ListFiscalClosuresQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="ListFiscalClosuresQuery"/>.</summary>
/// <param name="closures">The closures.</param>
/// <param name="executor">The query executor.</param>
/// <param name="presenter">The presenter.</param>
public sealed class ListFiscalClosuresQueryHandler(IRepository<DailyCorrispettiviClosure> closures, IQueryExecutor executor, FiscalClosurePresenter presenter)
    : IRequestHandler<ListFiscalClosuresQuery, FiscalClosurePageDto>
{
    /// <inheritdoc/>
    public Task<FiscalClosurePageDto> Handle(ListFiscalClosuresQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<DailyCorrispettiviClosure> Filter(IQueryable<DailyCorrispettiviClosure> query, ListFiscalClosuresQuery request)
    {
        if (request.FiscalDeviceId is { } device)
        {
            query = query.Where(c => c.FiscalDeviceId == device);
        }

        if (request.TransmissionStatus is { Length: > 0 } status)
        {
            query = query.Where(c => c.TransmissionStatus == status);
        }

        if (request.From is { } from)
        {
            query = query.Where(c => c.ClosureDate >= from);
        }

        if (request.To is { } to)
        {
            query = query.Where(c => c.ClosureDate <= to);
        }

        return query;
    }

    private async Task<FiscalClosurePageDto> HandleCoreAsync(ListFiscalClosuresQuery request, CancellationToken cancellationToken)
    {
        var page = request.Page ?? 1;
        var perPage = request.PerPage ?? GridRequest.DefaultPerPage;
        var query = Filter(closures.Query(), request);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(query.OrderByDescending(c => c.ClosureDate).ThenByDescending(c => c.ZReportNumber).ThenByDescending(c => c.Id).Skip((page - 1) * perPage).Take(perPage), cancellationToken).ConfigureAwait(false);
        var items = await presenter.PresentAsync(rows, cancellationToken).ConfigureAwait(false);
        var figures = await executor.ToListAsync(query.Select(c => new { c.TotalCash, c.TotalElectronicPayment, c.TotalAmount, c.TotalVatBreakdownJson, c.TransmissionStatus }), cancellationToken).ConfigureAwait(false);
        var kpis = new FiscalClosureKpisDto(
            figures.Sum(f => f.TotalCash),
            figures.Sum(f => f.TotalElectronicPayment),
            figures.Sum(f => f.TotalAmount),
            figures.Sum(f => (FiscalJson.Read<List<VatBreakdownRow>>(f.TotalVatBreakdownJson) ?? []).Sum(r => r.Vat)),
            figures.Count(f => string.Equals(f.TransmissionStatus, FiscalTransmissionStatuses.Pending, StringComparison.Ordinal) || string.Equals(f.TransmissionStatus, FiscalTransmissionStatuses.Rejected, StringComparison.Ordinal)));
        return new FiscalClosurePageDto(new GridPagedResult<FiscalClosureDto>(items, total, page, perPage), kpis);
    }
}
