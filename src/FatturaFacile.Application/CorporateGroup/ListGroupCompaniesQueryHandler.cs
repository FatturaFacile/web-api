// <copyright file="ListGroupCompaniesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="ListGroupCompaniesQuery"/>, ordered by code unless the grid sorts.</summary>
/// <param name="access">The access rules.</param>
/// <param name="companies">The companies.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListGroupCompaniesQueryHandler(CorporateAccess access, IRepository<Company> companies, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListGroupCompaniesQuery, GridResult<CompanyDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CompanyDto>> Handle(ListGroupCompaniesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CompanyDto>> HandleCoreAsync(ListGroupCompaniesQuery request, CancellationToken cancellationToken)
    {
        var actor = await access.ResolveAsync(cancellationToken).ConfigureAwait(false);
        actor.Require(CompanyPermissions.CompaniesView, companyId: null);
        var query = companies.Query();
        if (actor.ReachableCompanyIds() is { } reachable)
        {
            query = query.Where(c => reachable.Contains(c.Id));
        }

        return await gridQuery.ExecuteAsync(
            query.OrderBy(c => c.Code),
            CompanyGridColumns.Map,
            request.Grid,
            rows => rows.ProjectTo<CompanyDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
    }
}
