// <copyright file="RtiBillingHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ReturnableItems;
using MediatR;

namespace FatturaFacile.Application.ReturnableItems;

/// <summary>Demurrage and buyout billings.</summary>
/// <param name="billings">Demurrage billings of the company.</param>
/// <param name="service">Service doing the work.</param>
/// <param name="executor">Runs the queries.</param>
public sealed class RtiBillingHandlers(IRepository<RtiDemurrageBilling> billings, RtiBillingService service, IQueryExecutor executor)
    : IRequestHandler<ListRtiBillingsQuery, GridPagedResult<RtiBillingDto>>,
    IRequestHandler<GetRtiBillingQuery, RtiBillingDto>,
    IRequestHandler<PreviewRtiBillingQuery, IReadOnlyList<RtiBillingPreviewDto>>,
    IRequestHandler<GenerateRtiBillingsCommand, IReadOnlyList<RtiBillingDto>>,
    IRequestHandler<ApproveRtiBillingCommand, RtiBillingDto>,
    IRequestHandler<CancelRtiBillingCommand, RtiBillingDto>,
    IRequestHandler<InvoiceRtiBillingCommand, RtiBillingDto>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<RtiBillingDto>> Handle(ListRtiBillingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiBillingDto> Handle(GetRtiBillingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<RtiBillingPreviewDto>> Handle(PreviewRtiBillingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<RtiBillingDto>> Handle(GenerateRtiBillingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.GenerateAsync(request.Input, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiBillingDto> Handle(ApproveRtiBillingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.ApproveAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiBillingDto> Handle(CancelRtiBillingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.CancelAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<RtiBillingDto> Handle(InvoiceRtiBillingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return service.InvoiceAsync(request.Id, cancellationToken);
    }

    private async Task<GridPagedResult<RtiBillingDto>> HandleCoreAsync(ListRtiBillingsQuery request, CancellationToken cancellationToken)
    {
        var filter = request.Filter;
        var query = billings.Query();
        if (!string.IsNullOrEmpty(filter.Status))
        {
            query = query.Where(b => b.Status == filter.Status);
        }

        if (!string.IsNullOrEmpty(filter.BillingType))
        {
            query = query.Where(b => b.BillingType == filter.BillingType);
        }

        if (!string.IsNullOrEmpty(filter.CounterpartyType))
        {
            query = query.Where(b => b.CounterpartyType == filter.CounterpartyType);
        }

        if (filter.CounterpartyId is { } party)
        {
            query = query.Where(b => b.CounterpartyId == party);
        }

        var page = Math.Max(1, request.Page);
        var size = request.PerPage <= 0 ? 25 : Math.Min(request.PerPage, 200);
        var total = await executor.CountAsync(query, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(
            query.OrderByDescending(b => b.PeriodEnd).ThenByDescending(b => b.BillingNumber).Skip((page - 1) * size).Take(size),
            cancellationToken).ConfigureAwait(false);
        var items = new List<RtiBillingDto>();
        foreach (var row in rows)
        {
            items.Add(await service.ViewAsync(row, cancellationToken).ConfigureAwait(false));
        }

        return new GridPagedResult<RtiBillingDto>(items, total, page, size);
    }

    private async Task<RtiBillingDto> HandleCoreAsync(GetRtiBillingQuery request, CancellationToken cancellationToken)
    {
        var billing = await service.FindAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await service.ViewAsync(billing, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<RtiBillingPreviewDto>> HandleCoreAsync(PreviewRtiBillingQuery request, CancellationToken cancellationToken)
    {
        var groups = await service.CalculateAsync(request.Input, cancellationToken).ConfigureAwait(false);
        return [.. groups.Select(g => new RtiBillingPreviewDto(g.CounterpartyType, g.CounterpartyId, g.Currency, g.Lines.Sum(l => l.LineTotal), [.. g.Lines.Select(RtiBillingLineDto.From)]))];
    }
}
