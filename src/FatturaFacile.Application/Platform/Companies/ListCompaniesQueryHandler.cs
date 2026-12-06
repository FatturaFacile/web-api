// <copyright file="ListCompaniesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Companies;

/// <summary>
/// Handles <see cref="ListCompaniesQuery"/>; companies are ordered by code unless the grid sorts them.
/// </summary>
/// <param name="companies">The companies.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCompaniesQueryHandler(IRepository<Company> companies, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCompaniesQuery, GridResult<CompanyDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CompanyDto>> Handle(ListCompaniesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return gridQuery.ExecuteAsync(
            companies.Query().OrderBy(c => c.Code),
            CompanyGridColumns.Map,
            request.Grid,
            query => query.ProjectTo<CompanyDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
