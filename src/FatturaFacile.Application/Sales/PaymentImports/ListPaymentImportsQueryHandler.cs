// <copyright file="ListPaymentImportsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Handles <see cref="ListPaymentImportsQuery"/>: the imports without their credits.
/// </summary>
/// <param name="imports">The import repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListPaymentImportsQueryHandler(IRepository<PaymentImport> imports, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListPaymentImportsQuery, GridResult<PaymentImportDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<PaymentImportDto>> Handle(ListPaymentImportsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return gridQuery.ExecuteAsync(
            imports.Query().OrderByDescending(i => i.CreatedAt).ThenBy(i => i.Id),
            PaymentImportListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<PaymentImportDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
