// <copyright file="ListSupplierContractsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// Lists the supplier contracts (Laravel "SupplierContractController::index").
/// </summary>
/// <param name="contracts">The contracts (tenant and company scoped).</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListSupplierContractsQueryHandler(IRepository<SupplierContract> contracts, IGridQuery gridQuery)
    : IRequestHandler<ListSupplierContractsQuery, GridResult<SupplierContractDto>>
{
    /// <inheritdoc />
    public Task<GridResult<SupplierContractDto>> Handle(ListSupplierContractsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IQueryable<SupplierContract> Filter(IQueryable<SupplierContract> query, ListSupplierContractsQuery request)
    {
        if (!string.IsNullOrWhiteSpace(request.SupplierId))
        {
            var supplier = Guid.TryParse(request.SupplierId.Trim(), out var parsed) ? parsed : Guid.Empty;
            query = query.Where(c => c.SupplierId == supplier);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            query = query.Where(c => c.Status == status);
        }

        return query;
    }

    private async Task<GridResult<SupplierContractDto>> HandleCoreAsync(ListSupplierContractsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Filter(contracts.Query(), request).OrderBy(c => c.EndsAt).ThenBy(c => c.Id);
        var page = await gridQuery.ExecuteAsync(ordered, SupplierContractListing.Columns, request.Grid, rows => rows, cancellationToken).ConfigureAwait(false);
        return page.Map(SupplierContractPresenter.Map);
    }
}
