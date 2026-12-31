// <copyright file="ListOaiEreportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ListOaiEreportsQuery"/>.</summary>
/// <param name="reports">The reports.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOaiEreportsQueryHandler(IRepository<OaiEreport> reports, OaiStore store, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListOaiEreportsQuery, GridResult<OaiEreportDto>>
{
    private static readonly GridColumnMap<OaiEreport> Columns = new GridColumnMap<OaiEreport>()
        .Add("id", e => e.Id)
        .Add("kind", e => e.Kind)
        .Add("state", e => e.State)
        .Add("fiscal_id", e => e.FiscalId)
        .Add("type_code", e => e.TypeCode)
        .Add("document_id", e => e.DocumentId)
        .Add("created_at", e => e.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<OaiEreportDto>> Handle(ListOaiEreportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OaiEreportDto>> HandleCoreAsync(ListOaiEreportsQuery request, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var source = reports.Query().Where(e => e.CompanyId == company);
        if (request.Kind is { } kind)
        {
            source = source.Where(e => e.Kind == kind);
        }

        if (request.State is { } state)
        {
            source = source.Where(e => e.State == state);
        }

        if (request.FiscalId is { } fiscalId)
        {
            source = source.Where(e => e.FiscalId == fiscalId);
        }

        var ordered = source.OrderByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id);
        var result = await grid.ExecuteAsync(ordered, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OaiEreportDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<OaiEreportDto>([.. page.Items.Select(mapper.Map<OaiEreportDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
