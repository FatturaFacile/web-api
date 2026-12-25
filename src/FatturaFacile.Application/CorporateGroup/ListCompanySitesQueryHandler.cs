// <copyright file="ListCompanySitesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Handles <see cref="ListCompanySitesQuery"/>.</summary>
/// <param name="access">The access rules.</param>
/// <param name="sites">The rows.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCompanySitesQueryHandler(CorporateAccess access, IRepository<CompanySite> sites, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListCompanySitesQuery, GridResult<CompanySiteDto>>
{
    private static readonly GridColumnMap<CompanySite> Columns = new GridColumnMap<CompanySite>()
        .Add("code", s => s.Code)
        .Add("name", s => s.Name)
        .Add("site_type", s => s.SiteType)
        .Add("city", s => s.City)
        .Add("country", s => s.Country)
        .Add("is_active", s => s.IsActive);

    /// <inheritdoc/>
    public Task<GridResult<CompanySiteDto>> Handle(ListCompanySitesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CompanySiteDto>> HandleCoreAsync(ListCompanySitesQuery request, CancellationToken cancellationToken)
    {
        var company = await access.RequireCompanyAsync(request.CompanyId, CompanyPermissions.CompaniesView, cancellationToken).ConfigureAwait(false);
        var result = await gridQuery.ExecuteAsync(
            sites.Query().Where(r => r.CompanyId == company.Id).OrderBy(r => r.Code),
            Columns,
            request.Grid,
            rows => rows,
            cancellationToken).ConfigureAwait(false);
        return result.Page is { } page
            ? GridResult.FromPage(new GridPagedResult<CompanySiteDto>(mapper.Map<IReadOnlyList<CompanySiteDto>>(page.Items), page.Total, page.CurrentPage, page.PerPage))
            : GridResult.FromValues<CompanySiteDto>(result.Values!);
    }
}
