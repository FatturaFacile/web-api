// <copyright file="ListOaiCashiersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="ListOaiCashiersQuery"/>.</summary>
/// <param name="cashiers">The cashiers.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="grid">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListOaiCashiersQueryHandler(IRepository<OaiCashier> cashiers, OaiStore store, IGridQuery grid, IMapper mapper)
    : IRequestHandler<ListOaiCashiersQuery, GridResult<OaiCashierDto>>
{
    private static readonly GridColumnMap<OaiCashier> Columns = new GridColumnMap<OaiCashier>()
        .Add("id", c => c.Id)
        .Add("name", c => c.Name)
        .Add("email", c => c.Email)
        .Add("fiscal_id", c => c.FiscalId)
        .Add("status", c => c.Status)
        .Add("created_at", c => c.CreatedAt);

    /// <inheritdoc/>
    public Task<GridResult<OaiCashierDto>> Handle(ListOaiCashiersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<OaiCashierDto>> HandleCoreAsync(ListOaiCashiersQuery request, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var source = cashiers.Query().Where(c => c.CompanyId == company).OrderBy(c => c.Name).ThenBy(c => c.Id);
        var result = await grid.ExecuteAsync(source, Columns, request.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return GridResult.FromValues<OaiCashierDto>(result.Values!);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<OaiCashierDto>([.. page.Items.Select(mapper.Map<OaiCashierDto>)], page.Total, page.CurrentPage, page.PerPage));
    }
}
